using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

// 掛在：玩家（貓咪）身上
public class PlayerController : MonoBehaviour
{
    public float jumpForce = 13.5f;    // 跳躍力道，跳不夠高就調大
    public float walkForce = 30.0f;    // 走路推力
    public float maxWalkSpeed = 2.0f;  // 走路最高速度

    Rigidbody2D rigid2D;
    Animator animator;
    ContactFilter2D groundFilter;      // 用來判斷腳下有沒有踩到東西
    int key = 0;                       // 1 = 往右，-1 = 往左，0 = 沒按

    void Start()
    {
        rigid2D = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();

        // 只有「從下方撐住玩家」的接觸才算踩在地上
        groundFilter.SetNormalAngle(45f, 135f);
    }

    void Update()
    {
        if (Keyboard.current == null) return;

        // 1. Space 鍵跳躍（踩在雲上才能跳）
        bool isGrounded = rigid2D.IsTouching(groundFilter);
        if (Keyboard.current.spaceKey.wasPressedThisFrame && isGrounded)
        {
            rigid2D.AddForce(Vector2.up * jumpForce, ForceMode2D.Impulse);
        }

        // 2. 讀取左右方向鍵
        key = 0;
        if (Keyboard.current.rightArrowKey.isPressed) key = 1;
        if (Keyboard.current.leftArrowKey.isPressed) key = -1;

        // 3. 依左右方向翻轉角色
        if (key != 0)
        {
            transform.localScale = new Vector3(key, 1, 1);
        }

        // 4. 移動時播放走路動畫，站著不動時動畫停住
        if (animator != null)
        {
            animator.speed = Mathf.Abs(rigid2D.linearVelocity.x) / 2.0f;
        }

        // 5. 掉出畫面外就重新開始
        if (transform.position.y < -10)
        {
            SceneManager.LoadScene("GameScene");
        }
    }

    void FixedUpdate()
    {
        // 用 AddForce 推角色左右移動，並限制最高速度
        float speedX = Mathf.Abs(rigid2D.linearVelocity.x);
        bool isTurning = key * rigid2D.linearVelocity.x < 0;

        if (speedX < maxWalkSpeed || isTurning)
        {
            rigid2D.AddForce(Vector2.right * key * walkForce);
        }
    }

    // 碰到終點旗（旗子的 Collider 要勾 Is Trigger）
    void OnTriggerEnter2D(Collider2D other)
    {
        Debug.Log("過關！");
        SceneManager.LoadScene("ClearScene");
    }
}
