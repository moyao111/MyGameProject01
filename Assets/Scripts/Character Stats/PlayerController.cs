using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
/// <summary>
/// 人物移动
/// </summary>
public class PlayerController : MonoBehaviour
{
    private Rigidbody2D rb;
    private CircleCollider2D coll;
    private BoxCollider2D Discoll;
    public Animator anim;

    public float speed, jumpForce;
    private Transform cellingCheck;
    private Transform groundCheck;
    public LayerMask ground;

    public bool isGround, isJump;

    bool jumpPressed;
    int jumpCount;
    bool isHurt;
    private int attackCount = 3;
    private float cd = 1f;
    private float timer;
    // private bool skillAgain;
    private bool isDeadline;

    //private int coinNum;
    //private Text coinNum_text;
    private SpriteRenderer spriteRenderer;//受伤

    private NavMeshAgent agent;

    private Transform Canvas;
    private Transform ChatPanel;//是否在聊天
    private Transform Enemy;

    private int Level;


    public static PlayerController instance;
    public bool canReceiveInput;
    public bool InputReceived;

    public bool canArrow;
    public bool canSword=true;


    private int scenceNum;
    private void Awake()
    {
        instance = this;
    }

    // Start is called before the first frame update
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        coll = GetComponent<CircleCollider2D>();
        Discoll = GetComponent<BoxCollider2D>();
        anim = GetComponent<Animator>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        //coinNum_text = GameObject.Find("Canvas/coin/num").GetComponent<Text>();
        cellingCheck = transform.GetChild(0).transform;
        groundCheck = transform.GetChild(2).transform;
        Canvas = GameObject.Find("Canvas").transform;
        ChatPanel = Canvas.Find("ChatPanel").transform;
        Level = SceneManager.GetActiveScene().buildIndex - 1;//1 2 3
        canReceiveInput = true;
    }

    // Update is called once per frame
    void Update()
    {
        if (GameController.Instance.isPaused)
        {
            anim.SetFloat("running", 0);
            return;
        }
        if (GameController.Instance.isGameOver)
        {
            anim.SetFloat("running", 0);
            return;
        }
        if (isDeadline)
        {
            return;
        }
        if (ChatPanel.gameObject.activeInHierarchy)
        {
            return;
        }
        if (Input.GetButtonDown("Jump") && jumpCount > 0)
        {
            jumpPressed = true;
        }
        Crouch();
        //coinNum_text.text = coinNum.ToString();
        Hurt();
        //Attack();

    }
    private void FixedUpdate()
    {
        if (GameController.Instance.isPaused)
        {
            return;
        }
        if (GameController.Instance.isGameOver)
        {
            return;
        }
        //碰到地面  画一个圆圈，0.1检测地面
        isGround = Physics2D.OverlapCircle(groundCheck.position, 0.1f, ground);
        //isGround = coll.IsTouchingLayers(ground);//下坡不行
        if (ChatPanel.gameObject.activeInHierarchy)
        {
            return;
        }
        if (isDeadline)
        {
            SwitchAnim();
            return;
        }
        if (!isHurt)
        {
            GroundMovement();
        }
        SwitchAnim();
        Jump();

    }
    void GroundMovement()
    {
        float horizontaMove = Input.GetAxisRaw("Horizontal");
        rb.velocity = new Vector2(horizontaMove * speed, rb.velocity.y);

        if (horizontaMove != 0)
        {
            //人物朝向
            transform.localScale = new Vector3(horizontaMove, 1, 1);
        }
    }
    void Jump()
    {

        if (isGround)
        {
            jumpCount = 2;
            isJump = false;
        }

        if (jumpPressed && isGround)
        {
            Soundmanager.instance.GetAudio("跳跃");

            isJump = true;
            rb.velocity = new Vector2(rb.velocity.x, jumpForce);
            jumpCount--;
            jumpPressed = false;
        }
        else if (jumpPressed && jumpCount > 0 && isJump)
        {
            rb.velocity = new Vector2(rb.velocity.x, jumpForce);
            jumpCount--;
            jumpPressed = false;
        }
    }
    void SwitchAnim()
    {

        anim.SetFloat("running", Mathf.Abs(rb.velocity.x));

        if (isGround)
        {
            anim.SetBool("filp", false);
            anim.SetBool("jumping", false);
            anim.SetBool("falling", false);
            anim.SetBool("idle", true);
        }
        else if (!isGround && rb.velocity.y > 0)
        {
            if (jumpCount == 1)
            {
                anim.SetBool("jumping", true);
            }
            else
            {
                anim.SetBool("filp", true);
            }
        }
        else if (rb.velocity.y < 0)
        {
            anim.SetBool("jumping", false);
            anim.SetBool("filp", false);
            anim.SetBool("falling", true);
        }

    }
    void Hurt()
    {
        if (isHurt)
        {
            timer += Time.deltaTime;

            anim.SetBool("idle", true);
            anim.SetFloat("running", 0);
            spriteRenderer.color = new Color32(217, 138, 117, 255);

            if (timer >= cd/*Mathf.Abs(rb.velocity.x) < 0.02f*/)
            {
                spriteRenderer.color = new Color32(255, 255, 255, 255);
                anim.SetFloat("running", Mathf.Abs(rb.velocity.x));
                timer = 0;
                isHurt = false;
            }

        }
    }
    //趴下
    void Crouch()
    {
        if (!Physics2D.OverlapCircle(cellingCheck.position, 0.2f, ground))
        {
            if (Input.GetKey(KeyCode.S))
            {
                anim.SetBool("crouching", true);
                Discoll.enabled = false;
            }
            else
            {
                anim.SetBool("crouching", false);
                Discoll.enabled = true;
            }
        }
    }

    /// <summary>
    /// 攻击动画控制
    /// </summary>
    public void Attack()
    {
        if (canSword)
        {
          anim.SetTrigger("attack");
        }
        //if (canReceiveInput)//可升级
        //{
        //    InputReceived = true;
        //    canReceiveInput = false;
        //}
        //else
        //{
        //    return;
        //}

    }
    public void Skill()
    {
        if (canArrow)
        {
            anim.SetTrigger("Arrow");
        }
    }
    public void InputManger()
    {
        if (!canReceiveInput)
        {
            canReceiveInput = true;
        }
        else
        {
            canReceiveInput = false;
        }
    }
    //Animation Event  攻击玩家 扣血  但玩家防御力高 不受伤
    //void Hit()
    //{
    //    if (attackTarget != null)
    //    {
    //        var targetStats = attackTarget.GetComponent<CharacterStats>();
    //        targetStats.TakeDamage(characterStats, targetStats);
    //    }
    //}
    private void OnTriggerEnter2D(Collider2D collision)
    {
        //收集物品
        if (collision.tag == "Collection")
        {
            // Destroy(collision.gameObject);
            // coinNum += 1;
            Soundmanager.instance.GetAudio("Coin");
            collision.GetComponent<Animator>().Play("getIt");//isGot
                                                             // coinNum_text.text = coinNum.ToString();
        }
        //
        if (collision.tag == "DeadLine")
        {
            isDeadline = true;
            // GetComponent<AudioSource>().enabled = false;
            Invoke(nameof(Restart), 2f);
        }
    }
    //public void CoinCount()
    //{
    //    coinNum += 1;
    //}
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.tag == "Enemy")
        {
            Enemy = collision.gameObject.transform;
            if (anim.GetBool("falling"))
            {
                if (collision.gameObject.name == "A*Enemies")
                {

                    Enemy.gameObject.GetComponentInChildren<EnemyController>().Jumpon();
                }
                else
                {
                    Enemy.gameObject.GetComponent<EnemyController>().Jumpon();
                }
                // Destroy(collision.gameObject);
                rb.velocity = new Vector2(rb.velocity.x, jumpForce);
                anim.SetBool("jumping", true);
            }
            else if (transform.position.x < collision.gameObject.transform.position.x)
            {
                if (collision.gameObject.name != "A*Enemies")
                    Enemy.GetComponent<EnemyController>().AttackTrue();
                // rb.velocity = new Vector2(-0.1f, rb.velocity.y);
                isHurt = true;
            }
            else if (transform.position.x > collision.gameObject.transform.position.x)
            {
                if (collision.gameObject.name != "A*Enemies")
                    Enemy.GetComponent<EnemyController>().AttackTrue();
                //rb.velocity = new Vector2(0.1f, rb.velocity.y);
                isHurt = true;
            }
            else
            {
                Enemy.GetComponent<EnemyController>().AttackTrue();
                isHurt = true;
            }
        }
        if (isHurt)
        {
            switch (collision.gameObject.name)
            {
                case "Chomp":
                    GameController.Instance.UpdateHp(-1 * Level);
                    break;
                case "Gumba":
                    GameController.Instance.UpdateHp(-1 * Level);
                    break;
                case "Bat":
                    GameController.Instance.UpdateHp(-1 * Level);
                    break;
                case "ogre":
                    GameController.Instance.UpdateHp(-2 * Level);
                    break;
                case "A*Enemies":
                    GameController.Instance.UpdateHp(-2 * Level);
                    break;
                default:
                    break;
            }
        }
        //if (collision.gameObject.tag == "Sword")
        //{
        //    Destroy(collision.gameObject);
        //    canSword = true;
        //    //背包
        //}
        //if (collision.gameObject.tag == "Arrow")
        //{
        //    Destroy(collision.gameObject);
        //    canArrow = true;
        //    //背包
        //}
    }
    //
    private void Restart()
    {
        //  ClientManager.Instance.scenceNum += 1;
        //激活当前场景
        if (SceneManager.GetActiveScene().buildIndex == 2)//2 3 4
        {

        }
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void PlayerDie()
    {
        GameController.Instance.PlayerDie();
    }
}
