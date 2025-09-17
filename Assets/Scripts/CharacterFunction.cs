using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CharacterFunction : MonoBehaviour
{
    public float MoveSpeed;
    Rigidbody2D myRigidBody;
    public float JumpSpeed;

    public Transform groundCheck;
    public float groundRadius;
    public LayerMask whatIsGround;

    bool isGround;

    Animator myAnimator;
    Vector3 RespawnPoint;

    public AudioSource JumpSound;
    public AudioSource CoinSound;
    public AudioSource WalkSound;

    public float normalGravity = 10f;

    // ✅ 记录走路声是否正在播放，避免每帧重复 Play/Stop
    private bool isWalkingSoundPlaying = false;

    public bool CanITakeDamage = true;

    void Start()
    {
        myRigidBody = GetComponent<Rigidbody2D>();
        myAnimator = GetComponent<Animator>();
        RespawnPoint = transform.position;

        // 初始化角色的重力值
        myRigidBody.gravityScale = normalGravity;
    }

    void Update()
    {
        // 检查是否在地面
        isGround = Physics2D.OverlapCircle(groundCheck.position, groundRadius, whatIsGround);

        float h = Input.GetAxisRaw("Horizontal");

        // ---- 左右移动 ----
        if (Mathf.Abs(h) > 0.01f)        // 有水平输入
        {
            myRigidBody.velocity = new Vector2(h * MoveSpeed, myRigidBody.velocity.y);
            transform.localScale = new Vector3(Mathf.Sign(h), 1, 1);

            // 只在开始走时播放走路声
            if (!isWalkingSoundPlaying)
            {
                WalkSound.loop = true;   // 建议走路声循环
                WalkSound.Play();
                isWalkingSoundPlaying = true;
            }
        }
        else                              // 没有水平输入
        {
            myRigidBody.velocity = new Vector2(0, myRigidBody.velocity.y);

            // 只在真正停下时停止走路声
            if (isWalkingSoundPlaying)
            {
                WalkSound.Stop();
                isWalkingSoundPlaying = false;
            }
        }

        // ---- 跳跃 ----
        if (Input.GetButtonDown("Jump") && isGround)
        {
            myRigidBody.velocity = new Vector2(myRigidBody.velocity.x, JumpSpeed);
            JumpSound.PlayOneShot(JumpSound.clip);   // 一次性播放
            if (isWalkingSoundPlaying)
            {
                WalkSound.Stop();
                isWalkingSoundPlaying = false;
            }
        }

        // 动画参数
        myAnimator.SetFloat("Speed", Mathf.Abs(myRigidBody.velocity.x));
        myAnimator.SetBool("isGround", isGround);
        myAnimator.SetFloat("Climb", Mathf.Abs(myRigidBody.velocity.y));
    }

    IEnumerator TakeDamage()
    {
        CanITakeDamage = false;
        FindObjectOfType<GameManager>().Life -= 1;
        GetComponent<SpriteRenderer>().color = Color.red;
        yield return new WaitForSeconds(2f);
        GetComponent<SpriteRenderer>().color = Color.white;
        CanITakeDamage = true;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("DeadZone"))
        {
            transform.position = RespawnPoint;
            FindObjectOfType<GameManager>().Life -= 1;
            StartCoroutine(TakeDamage());
        }
        else if (other.CompareTag("Trap") && CanITakeDamage)
        {
            StartCoroutine(TakeDamage());
        }

        if (other.CompareTag("CheckPoint"))
        {
            RespawnPoint = transform.position;
        }
        if (other.CompareTag("Coin"))
        {
            other.gameObject.SetActive(false);
            FindObjectOfType<GameManager>().Coin += 1;
            CoinSound.PlayOneShot(CoinSound.clip);   // 一次性播放
        }
    }

    private void OnTriggerStay2D(Collider2D other)
    {
        if (other.CompareTag("Ladder"))
        {
            myRigidBody.gravityScale = 0; // 爬梯子时重力为0
            float verticalInput = Input.GetAxisRaw("Vertical");
            myRigidBody.velocity = new Vector2(0, verticalInput * MoveSpeed);
            myAnimator.SetBool("isClimb", true);
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Ladder"))
        {
            myRigidBody.gravityScale = normalGravity; // 离开梯子恢复正常重力
            myAnimator.SetBool("isClimb", false);
        }
    }
}