using System.Collections.Generic;
using UnityEditor;
using UnityEditor.Animations;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

// 編輯器工具：選單 HW8 > Build Game，自動組好作業 8 的場景
public static class HW8Builder
{
    const string Img = "Assets/Images/";
    const string SamplePath = "Assets/Scenes/SampleScene.unity";
    const string GamePath = "Assets/Scenes/GameScene.unity";
    const string ClearPath = "Assets/Scenes/ClearScene.unity";

    [MenuItem("HW8/Build Game")]
    public static void Build()
    {
        if (EditorApplication.isPlaying) { Debug.LogError("[HW8] Stop Play mode first."); return; }

        // 1. 圖片設定成單張 Sprite
        foreach (string n in new[] { "background", "background_clear", "cat", "cat_walk1", "cat_walk2", "cat_walk3", "cloud", "flag" })
        {
            var ti = AssetImporter.GetAtPath(Img + n + ".png") as TextureImporter;
            if (ti == null) { Debug.LogError("[HW8] Missing image: " + n); return; }
            ti.textureType = TextureImporterType.Sprite;
            ti.spriteImportMode = SpriteImportMode.Single;
            ti.spritePixelsPerUnit = 100;
            ti.mipmapEnabled = false;
            ti.SaveAndReimport();
        }

        // 2. 準備兩個場景（SampleScene 改名成 GameScene，並複製一份當 ClearScene）
        EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        if (AssetDatabase.LoadAssetAtPath<SceneAsset>(GamePath) == null)
        {
            string err = AssetDatabase.MoveAsset(SamplePath, GamePath);
            if (!string.IsNullOrEmpty(err)) { Debug.LogError("[HW8] " + err); return; }
        }
        if (AssetDatabase.LoadAssetAtPath<SceneAsset>(ClearPath) == null)
            AssetDatabase.CopyAsset(GamePath, ClearPath);

        AnimatorController controller = BuildWalkAnimation();

        BuildClearScene();
        BuildGameScene(controller);

        // 3. 兩個場景加進 Build Profiles 的 Scene List
        EditorBuildSettings.scenes = new[]
        {
            new EditorBuildSettingsScene(GamePath, true),
            new EditorBuildSettingsScene(ClearPath, true)
        };
        AssetDatabase.SaveAssets();
        Debug.Log("[HW8] Build finished OK");
    }

    static Sprite Load(string n)
    {
        return AssetDatabase.LoadAssetAtPath<Sprite>(Img + n + ".png");
    }

    static AnimatorController BuildWalkAnimation()
    {
        if (!AssetDatabase.IsValidFolder("Assets/Animations"))
            AssetDatabase.CreateFolder("Assets", "Animations");

        const string clipPath = "Assets/Animations/Walk.anim";
        const string ctrlPath = "Assets/Animations/CatAnimator.controller";

        var old = AssetDatabase.LoadAssetAtPath<AnimatorController>(ctrlPath);
        if (old != null) return old;

        var clip = new AnimationClip { frameRate = 10 };
        var binding = EditorCurveBinding.PPtrCurve("", typeof(SpriteRenderer), "m_Sprite");
        var keys = new ObjectReferenceKeyframe[3];
        for (int i = 0; i < 3; i++)
            keys[i] = new ObjectReferenceKeyframe { time = i * 0.1f, value = Load("cat_walk" + (i + 1)) };
        AnimationUtility.SetObjectReferenceCurve(clip, binding, keys);

        var settings = AnimationUtility.GetAnimationClipSettings(clip);
        settings.loopTime = true;
        AnimationUtility.SetAnimationClipSettings(clip, settings);
        AssetDatabase.CreateAsset(clip, clipPath);

        var ctrl = AnimatorController.CreateAnimatorControllerAtPath(ctrlPath);
        ctrl.AddMotion(clip);
        return ctrl;
    }

    static void ClearOldObjects(Scene scene)
    {
        foreach (GameObject go in scene.GetRootGameObjects())
            if (go.GetComponent<Camera>() == null && !go.name.Contains("Light"))
                Object.DestroyImmediate(go);
    }

    static GameObject NewSprite(string name, string sprite, Vector3 pos, int order)
    {
        var go = new GameObject(name);
        var sr = go.AddComponent<SpriteRenderer>();
        sr.sprite = Load(sprite);
        sr.sortingOrder = order;
        go.transform.position = pos;
        return go;
    }

    static Camera SetupCamera()
    {
        Camera cam = Camera.main;
        cam.orthographic = true;
        cam.orthographicSize = 5;
        cam.clearFlags = CameraClearFlags.SolidColor;
        cam.backgroundColor = new Color(0.05f, 0.09f, 0.17f);
        cam.transform.position = new Vector3(0, 0, -10);
        return cam;
    }

    static void BuildGameScene(AnimatorController controller)
    {
        Scene scene = EditorSceneManager.OpenScene(GamePath, OpenSceneMode.Single);
        ClearOldObjects(scene);
        Camera cam = SetupCamera();

        // 背景
        var bg = NewSprite("background", "background", new Vector3(0, 12, 0), -10);
        bg.transform.localScale = new Vector3(8, 19, 1);

        // 雲朵平台：Rigidbody2D（Kinematic）+ BoxCollider2D
        var clouds = new List<Vector2>
        {
            new Vector2(0f, -1f),    new Vector2(1.5f, 1.1f),  new Vector2(-0.2f, 3.2f),
            new Vector2(-1.7f, 5.3f), new Vector2(0f, 7.4f),   new Vector2(1.7f, 9.5f),
            new Vector2(0f, 11.6f),  new Vector2(-1.6f, 13.7f), new Vector2(0.1f, 15.8f)
        };
        var parent = new GameObject("clouds").transform;
        for (int i = 0; i < clouds.Count; i++)
        {
            var c = NewSprite("cloud" + (i + 1), "cloud", clouds[i], 0);
            c.transform.SetParent(parent);
            var rb = c.AddComponent<Rigidbody2D>();
            rb.bodyType = RigidbodyType2D.Kinematic;
            var box = c.AddComponent<BoxCollider2D>();
            box.size = new Vector2(1.2f, 0.45f);
            box.offset = new Vector2(0f, 0.02f);
        }

        // 終點旗：Collider 勾 Is Trigger
        Vector2 last = clouds[clouds.Count - 1];
        var flag = NewSprite("flag", "flag", new Vector3(last.x + 0.2f, last.y + 0.72f, 0), 1);
        var fc = flag.AddComponent<BoxCollider2D>();
        fc.size = new Vector2(0.6f, 1.0f);
        fc.isTrigger = true;

        // 玩家：Rigidbody2D + CircleCollider2D + Animator + PlayerController
        var cat = NewSprite("cat", "cat", new Vector3(0, -0.3f, 0), 2);
        var body = cat.AddComponent<Rigidbody2D>();
        body.gravityScale = 3;
        body.constraints = RigidbodyConstraints2D.FreezeRotation;
        body.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
        body.sleepMode = RigidbodySleepMode2D.NeverSleep;
        var circle = cat.AddComponent<CircleCollider2D>();
        circle.radius = 0.25f;
        circle.offset = new Vector2(0f, -0.2f);
        cat.AddComponent<Animator>().runtimeAnimatorController = controller;
        cat.AddComponent<PlayerController>();

        // 相機跟隨
        var cc = cam.GetComponent<CameraController>();
        if (cc == null) cc = cam.gameObject.AddComponent<CameraController>();
        cc.player = cat.transform;

        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);
    }

    static void BuildClearScene()
    {
        Scene scene = EditorSceneManager.OpenScene(ClearPath, OpenSceneMode.Single);
        ClearOldObjects(scene);
        SetupCamera();
        // 橫向畫面時，用遊戲背景補滿過關圖的左右兩側
        var side = NewSprite("background", "background", Vector3.zero, -10);
        side.transform.localScale = new Vector3(8, 3.5f, 1);
        NewSprite("background_clear", "background_clear", Vector3.zero, 0);
        new GameObject("ClearDirector").AddComponent<ClearDirector>();
        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);
    }
}
