using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

// 掛在：ClearScene 裡的空物件 ClearDirector 身上
public class ClearDirector : MonoBehaviour
{
    void Update()
    {
        // 按一下畫面就回到遊戲場景
        if (Pointer.current != null && Pointer.current.press.wasPressedThisFrame)
        {
            SceneManager.LoadScene("GameScene");
        }
    }
}
