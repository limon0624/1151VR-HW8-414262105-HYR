using UnityEngine;

// 掛在：GameScene 的 Main Camera 身上
public class CameraController : MonoBehaviour
{
    public Transform player;   // 在 Inspector 把貓咪拖進來

    void LateUpdate()
    {
        if (player == null) return;

        // 只同步 y 座標，x 和 z 維持不變
        transform.position = new Vector3(
            transform.position.x,
            player.position.y,
            transform.position.z);
    }
}
