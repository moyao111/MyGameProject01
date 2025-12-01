using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.SceneManagement;

public enum EnemyStates { GUARD, PATROL, CHASE, DEAD }//站桩 巡逻 追击  死亡
public enum EnemyType { CHASE_walk, CHASE_walkjump, CHASE_flyupdown, CHASE_flyleftright }
//[RequireComponent(typeof(NavMeshAgent))]//自动生成代理属性
[RequireComponent(typeof(CharacterStats))]
//[RequireComponent(typeof(Rigidbody2D))]//碰撞体圆形才不会卡

public class EnemyController : MonoBehaviour/*, IEndGameObserver*/
{
    private EnemyStates enemyStates;//枚举类型  公有就可以选


    private Rigidbody2D rb;
    private NavMeshAgent agent;
    private Animator animator;
    private Collider2D coll;
    public LayerMask Ground;//?
    private Transform leftOrToppoint, rightOrButtompoint;
    public float Speed, JumpForce;
    private float leftxOrTopY, rightxOrButtomy;

    private bool FaceLeftOrIsUp = true;

    private CharacterStats characterStats;
    [Header("Basic Settings")]
    public float sightRadius;//视野范围

    public bool isGuard;
    public EnemyType enemyType;
    private float speed;

    public float lookAtTime;
    private float remainLookAtTime;
    private float lastAttackTime;

    [Header("Patrol State")]//巡逻范围
    public float patrolRange;
    private Vector2 wayPoint_l;//目的点
    private Vector2 wayPoint_r;//目的点
    private Vector3 GuardPos;//初始位置
    private Quaternion GuardRotation;

    protected GameObject attackTarget;


    bool isWalk;
    bool isChase;
    bool isFollow;
    bool isDead;
    bool playerDead;

    private EnemyAI enemyAI;
    private Vector3 FistPosition;
    private Transform AIEnemiesPos;

    public static EnemyController instance;

    private Transform Playertarget;


    private void Awake()
    {
        instance = this;
        if (enemyType== EnemyType.CHASE_flyupdown&&gameObject.name == "EnemyGFX")
        {
            rb = gameObject.GetComponentInParent<Rigidbody2D>();
            AIEnemiesPos = GameObject.Find("A*EnemiesPosUp").GetComponent<Transform>();
            FistPosition = gameObject.GetComponentInParent<Transform>().position;
        }
        else if( enemyType == EnemyType.CHASE_flyleftright && gameObject.name == "EnemyGFX")
        {
            rb = gameObject.GetComponentInParent<Rigidbody2D>();
            AIEnemiesPos = GameObject.Find("A*EnemiesPosLe").GetComponent<Transform>();
            FistPosition = gameObject.GetComponentInParent<Transform>().position;
        }
        else
        {
            rb = GetComponent<Rigidbody2D>();
        }
        Playertarget = GameObject.Find("Player").transform;
        agent = GetComponent<NavMeshAgent>();
        animator = GetComponent<Animator>();
        coll = GetComponent<Collider2D>();
        enemyAI = gameObject.GetComponentInParent<EnemyAI>();
        //巡航点
        leftOrToppoint = gameObject.transform.GetChild(0);
        rightOrButtompoint = gameObject.transform.GetChild(1);
       // transform.DetachChildren(); //断开与子物体连接
        //左右上下判断
        if (enemyType == EnemyType.CHASE_walk || enemyType == EnemyType.CHASE_walkjump || enemyType == EnemyType.CHASE_flyleftright)
        {
            leftxOrTopY = leftOrToppoint.position.x;
            rightxOrButtomy = rightOrButtompoint.position.x;
           // if (gameObject.name == "ogre")
             //   wayPoint_l = new Vector2(leftxOrTopY, transform.position.y);//目标点
            //   wayPoint_r = new Vector2(rightxOrButtomy, transform.position.y);

        }
        else if (enemyType == EnemyType.CHASE_flyupdown)
        {
            leftxOrTopY = leftOrToppoint.position.y;
            rightxOrButtomy = rightOrButtompoint.position.y;

        }
        Destroy(leftOrToppoint.gameObject);
        Destroy(rightOrButtompoint.gameObject);

      //  speed = agent.speed;
        GuardPos = transform.position;
        GuardRotation = transform.rotation;
        remainLookAtTime = lookAtTime;//巡逻计时器
        characterStats = GetComponent<CharacterStats>();
    }
    //play后运行
    private void Start()
    {
        if (isGuard)//站桩怪
        {
            enemyStates = EnemyStates.GUARD;
        }
        else//巡逻怪   先做这个
        {
            enemyStates = EnemyStates.PATROL;
           
            //if (gameObject.name == "ogre")
            //    Movement();
        }
        //  GameManager.Instance.AddObserver(this);
    }
    //脚本启用调用 awake  start 中间
    //切换场景使用  直接开启可能会找不到gamemanager保错
    //private void OnEnable()
    //{
    //    GameManager.Instance.AddObserver(this);
    //}
    //禁用/销毁后调用
    private void OnDisable()
    {
        //gamemanager没有激活就返回
        // if (!GameManager.IsInitialized) return;
        //  GameManager.Instance.RemoveObserver(this);
    }
    private void Update()
    {
        if (GameController.Instance.isGameOver)
        {
            isDead = true;
            return;
        }
        //if (characterStats.CurrentHealth == 0)
        //{
        //    isDead = true;
        //}//先不用玩家攻击  直接踩si
        if (!playerDead)
        {
           // Debug.Log("Start" + gameObject.name);
            SwitchStates();
             SwitchAnimator();
           // Movement();
            lastAttackTime -= Time.deltaTime;
        }
    }

    private void OriginalPoint()
    {
       // if(enemyAI.Target.position == transform.position)
    }
    /// <summary>
    /// 关联在一起 bool值
    /// </summary>
    void SwitchAnimator()
    {
        if (enemyType == EnemyType.CHASE_walk && gameObject.name == "ogre")
            animator.SetBool("run", isWalk);

        //animator.SetBool("Chase", isChase);
        //animator.SetBool("Follow", isFollow);
        //  animator.SetBool("Critical", characterStats.isCritical);
        animator.SetBool("Death", isDead);
    }
    //动画事件  销毁敌人 
    void Death()
    {
        if (gameObject.name == "EnemyGFX")
        {
           gameObject.GetComponentInParent<Collider2D>().enabled = false;
        }
        else
        {

            GetComponent<Collider2D>().enabled = false;
        }
        if (gameObject.name == "EnemyGFX")
        {
            Destroy(gameObject.transform.parent.gameObject);
        }
        else
        {

            Destroy(gameObject);
        }
    }
    //玩家引用 死亡
    public void Jumpon()
    {
        //animator.SetTrigger("Death");
      //  isWalk = false;
         isDead = true;
        Soundmanager.instance.GetAudio("赤手空拳击中");
        if (gameObject.name == "EnemyGFX")
        {
            enemyAI.Isdead = true;
        }
    }
    public void Gethit()
    {
        //animator.SetTrigger("Death");
        //  isWalk = false;
       // if (gameObject!=null)
       // {
       // Destroy(gameObject);
       //// Soundmanager.instance.GetAudio("赤手空拳击中");
       // if (gameObject.name == "EnemyGFX")
       // {
       //     enemyAI.Isdead = true;
       // } 
       // }
       // isDead = true;
    }
    /// <summary>
    /// 状态切换方法
    /// </summary>
    void SwitchStates()
    {
        if (isDead) return;  //用动画事件更快
        //{
        //    enemyStates = EnemyStates.DEAD;
        //}
        //如果发现player 切换到chase
        else if ((enemyType == EnemyType.CHASE_flyupdown || enemyType == EnemyType.CHASE_flyleftright|| gameObject.name == "EnemyGFX") &&FoundPlayer())
        {
           
                    enemyStates = EnemyStates.CHASE;//直接切换状态
                   Debug.Log("找到player");
            
        }
        if (gameObject.name == "ogre" && TargetInAttackRange()&& FoundPlayer())
        {
            enemyStates = EnemyStates.CHASE;
         //   Debug.Log("发现player");
        }
        switch (enemyStates)
        {
            #region 站桩
            //case EnemyStates.GUARD://先不考虑站桩
            //    isChase = false;
            //    if (transform.position != GuardPos)
            //    {
            //        isWalk = true;
            //        agent.isStopped = false;
            //        agent.destination = GuardPos;

            //        if (Vector3.SqrMagnitude(GuardPos - transform.position) <= agent.stoppingDistance)//计算两个v3距离 性能消耗较低 小游戏相差不大
            //        {
            //            isWalk = false;
            //            transform.rotation = Quaternion.Lerp(transform.rotation, GuardRotation, 0.01f);//插值  0-1值越大移动越快
            //        }
            //    }
            //    break;
            #endregion
            case EnemyStates.PATROL:  //巡逻
                //isChase = false;
                isWalk = true;
                // agent.speed = speed * 0.5f;//乘法比除法耗费性能低
               // Debug.Log("update" + gameObject.name);
                if (enemyType == EnemyType.CHASE_walk && gameObject.name == "aaa")
                {
               
            
                    //Debug.Log(wayPoint_l+" "+wayPoint_r);
                    //   Vector2 nowPosition =new Vector2 (transform.position.x, transform.position.y);
                    //    Debug.Log(Vector2.Distance(wayPoint_l, nowPosition));
                    //if (Vector2.Distance(wayPoint_l, nowPosition) <= 1.5f || Vector2.Distance(wayPoint_r, nowPosition) <= 1.5f/*agent.stoppingDistance*/)//到巡逻点距离小于stoppingDistance
                    //{
                    //    Debug.Log("update" + gameObject.name);
                    //    isWalk = false;//不能动
                    //    if (remainLookAtTime > 0)//计时器 
                    //    {
                    //        remainLookAtTime -= Time.deltaTime;
                    //    }
                    //    else
                    //    {
                    //        Movement();
                    //    }
                    //}
                    //else//到巡逻点距离大于stoppingDistance
                    //{
                    //    isWalk = true;
                    //    // agent.destination = wayPoint;
                    //}
                }
                else
                {
                    //if (isFollow)
                    //{
                    //    return;
                    //}
                    Movement();
                }
                break;
            case EnemyStates.CHASE:  //追击 或者攻击
                                     //追player
                                     //配合动画

                if (gameObject.name == "EnemyGFX")
                {
                    if (!FoundPlayer())
                    {
                        //TODO:拉脱会到上一个状态
                        isFollow = false;
                        if (remainLookAtTime > 0)//计时器
                        {
                            enemyAI.Target = gameObject.GetComponentInParent<Transform>();//脱的那一刻就停下来                                                                                 //  agent.destination = transform.position;//脱的那一刻就停下来
                            remainLookAtTime -= Time.deltaTime;
                        }
                        else if (isGuard)//为0后 判断是否站桩
                        {
                            enemyStates = EnemyStates.GUARD;
                        }
                        else
                        {
                         //  Debug.Log(Vector3.Distance(transform.GetComponentInParent<Transform>().position, FistPosition));

                            //判断                  
                            if (Vector3.Distance(transform.GetComponentInParent<Transform>().position, FistPosition) >= 1f)
                            {
                                Debug.Log(1);
                                enemyAI.speed = 100;
                                enemyAI.Target = AIEnemiesPos;
                                enemyAI.TransfromLocal();
                            }
                            else
                            {
                               Debug.Log(2);
                                enemyAI.enabled = false;
                                enemyStates = EnemyStates.PATROL;
                            }
                        }
                    }
                    else
                    {
                        isFollow = true;
                        enemyAI.Target =Playertarget ;
                        if (SceneManager.GetActiveScene().buildIndex==4)
                        {
                           enemyAI.speed = 400;
                        }
                        else if(SceneManager.GetActiveScene().buildIndex == 3)
                        {
                            enemyAI.speed = 300;
                        }
                        else if(SceneManager.GetActiveScene().buildIndex == 2)
                        {

                            enemyAI.speed = 200;
                        }
                        enemyAI.enabled = true;//ai追踪
                                               // agent.isStopped = false;
                                               //agent.destination = attackTarget.transform.position;
                    }
                }
               // 在攻击范围内则攻击
                if (enemyType == EnemyType.CHASE_walk && gameObject.name == "ogre")
                {
                    if (TargetInAttackRange() || TargetInSkillRange())
                    {
                        //  isFollow = false;
                        // agent.isStopped = true;
                        animator.SetTrigger("Attack");
                        rb.velocity = new Vector2(rb.velocity.x, JumpForce);
                        //if (lastAttackTime < 0)//一直递减
                        //{
                        //    lastAttackTime = characterStats.attackData.coolDown;
                        //    暴击判断
                        //    characterStats.isCritical = Random.value < characterStats.attackData.criticalChance;//后面一直是true
                        //    执行攻击
                        //    Attack();

                        //}
                    }
                }
                break;
            //case EnemyStates.DEAD:
            //    coll.enabled = false;//碰撞体 防止玩家检查到 继续攻击
            //    rb.bodyType = RigidbodyType2D.Kinematic;
            //    //  agent.enabled = false;
            //     Destroy(gameObject, 0.5f);
            //    break;
        }
    }

    void CloseEnemyAI()
    {
        enemyAI.enabled = false;
    }
    public void AttackTrue()
    {
        //if (gameObject.name== "ogre" || gameObject.name== "Chomp")
        //{
        // animator.SetTrigger("Attack");
        //}
    }
    //private void OnCollisionEnter2D(Collision2D collision)
    //{
    //    if (collision.transform.tag=="Player")
    //    {
    //       Debug.Log(gameObject.name);
    //        if (gameObject.name == "ogre" || gameObject.name == "Chomp")
    //            animator.SetTrigger("Attack");

    //    }
    //}
    void Attack()
    {
        transform.LookAt(attackTarget.transform);
        if (TargetInAttackRange())
        {
            // Debug.Log("Attack");
            //进身攻击动画
            animator.SetTrigger("Attack");
        }
        if (TargetInSkillRange())//并列
        {
            // Debug.Log("Skill");
            //技能攻击动画
            animator.SetTrigger("Skill");
        }
    }
    bool TargetInAttackRange()
    {
        if (attackTarget != null)
        {
            // Debug.Log(Vector3.Distance(attackTarget.transform.position, transform.position) <= characterStats.attackData.attackRange);
            return Vector3.Distance(attackTarget.transform.position, transform.position) <= characterStats.attackData.attackRange;
        }
        else
        {
            return false;
        }
    }
    bool TargetInSkillRange()
    {
        //Debug.Log(" TargetInSkillRange1");
        if (attackTarget != null)
        {
            //Debug.Log(Vector3.Distance(attackTarget.transform.position, transform.position));
            return Vector3.Distance(attackTarget.transform.position, transform.position) <= characterStats.attackData.skillRange;//false 不能设置为0 最近才0.98
        }
        else
        {
            return false;
        }
    }
    /// <summary>
    /// 是否发现玩家  半径 碰撞体
    /// </summary>
    /// <returns></returns>
    bool FoundPlayer()
    {
        var colliders = Physics2D.OverlapCircleAll(transform.position, sightRadius);//中心 半径  检测到碰撞体
        foreach (var target in colliders)
        {
            if (target.CompareTag("Player"))
            {
                attackTarget = target.gameObject;
                return true;
            }
        }
        attackTarget = null;

        return false;


    }
    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.blue;
        Gizmos.DrawWireSphere(transform.position, sightRadius);
    }


    /// <summary>
    /// 移动
    /// </summary>
    void Movement()
    {
        remainLookAtTime = lookAtTime;

        if (FaceLeftOrIsUp)//面向左侧或上侧
        {
            switch (enemyType)
            {           
                case EnemyType.CHASE_walk:
                    // rb.velocity = new Vector2(-Speed, rb.velocity.y);
                    if (transform.position.x <= leftxOrTopY)
                    {
                        if ( gameObject.name == "ogre")
                        {
                            if (isDead) return;
                            isWalk = false;
                            rb.velocity = new Vector2(0, rb.velocity.y);
                            Invoke(nameof(TransformLocalLeft), 2f);
                        }
                        else
                        {
                            
                            TransformLocalLeft();
                        }
                    }
                    else
                    {
                      //  Debug.Log("FaceLeftOrIsUp：" + FaceLeftOrIsUp);
                      //  Debug.Log(transform.position.x < leftxOrTopY);
                      //  Debug.Log(transform.position.x);
                      //  Debug.Log(leftxOrTopY);
                        rb.velocity = new Vector2(-Speed, rb.velocity.y);
                    }
                    break;
                case EnemyType.CHASE_walkjump:
                    // wayPoint = new Vector2(leftxOrTopY, transform.position.y);//目标点
                    if (coll.IsTouchingLayers(Ground))
                    {
                        // animator.SetBool("jumping", true);
                        rb.velocity = new Vector2(-Speed, JumpForce);
                    }
                    if (transform.position.x < leftxOrTopY)
                    {
                        TransformLocalLeft();
                    }
                    break;
                case EnemyType.CHASE_flyupdown:
                    //  wayPoint = new Vector2( transform.position.x,leftxOrTopY);//目标点
                    rb.velocity = new Vector2(rb.velocity.x, Speed);
                    if (transform.position.y > leftxOrTopY)
                    {
                        FaceLeftOrIsUp = false;
                    }
                    break;
                case EnemyType.CHASE_flyleftright:
                    //  wayPoint = new Vector2(leftxOrTopY, transform.position.y);//目标点
                    rb.velocity = new Vector2(-Speed, rb.velocity.y);
                    if (transform.position.x < leftxOrTopY)
                    {
                        TransformLocalLeft();
                    }
                    break;
                default:
                    break;
            }
        }
        else//面向右侧或下侧
        {
            switch (enemyType)
            {
                case EnemyType.CHASE_walk:
                    // wayPoint_l = new Vector2(rightxOrButtomy, transform.position.y);//目标点
                  
                    if (transform.position.x > rightxOrButtomy)
                    {
                        if (gameObject.name == "ogre")
                        {
                            isWalk = false;
                            rb.velocity = new Vector2(0, rb.velocity.y);
                            Invoke(nameof(TransformLocalRight), 2f);
                        }
                        else
                        {
                            TransformLocalRight();
                        }
                    }
                    else
                    {
                       // Debug.Log("FaceLeftOrIsUp：" + FaceLeftOrIsUp);
                       // Debug.Log(transform.position.x < leftxOrTopY);
                       // Debug.Log(transform.position.x);
                       // Debug.Log(leftxOrTopY);
                        rb.velocity = new Vector2(Speed, rb.velocity.y);
                    }
                    break;
                case EnemyType.CHASE_walkjump:
                    //   wayPoint = new Vector2(rightxOrButtomy, transform.position.y);//目标点
                    if (coll.IsTouchingLayers(Ground))
                    {
                        //animator.SetBool("jumping", true);
                        rb.velocity = new Vector2(Speed, JumpForce);
                    }
                    if (transform.position.x > rightxOrButtomy)
                    {
                        TransformLocalRight();
                    }
                    break;
                case EnemyType.CHASE_flyupdown:
                    //   wayPoint = new Vector2(transform.position.x, rightxOrButtomy);//目标点
                    rb.velocity = new Vector2(rb.velocity.x, -Speed);
                    if (transform.position.y < rightxOrButtomy)
                    {
                        FaceLeftOrIsUp = true;
                    }
                    break;
                case EnemyType.CHASE_flyleftright:
                    //  wayPoint = new Vector2(rightxOrButtomy, transform.position.y);//目标点
                    rb.velocity = new Vector2(Speed, rb.velocity.y);
                    if (transform.position.x > rightxOrButtomy)
                    {
                        TransformLocalRight();
                    }
                    break;
                default:
                    break;
            }
        }

    }
    private void TransformLocalLeft()
    {
        transform.localScale = new Vector3(-1, 1, 1);
        FaceLeftOrIsUp = false;
    }
    private void TransformLocalRight()
    {
        transform.localScale = new Vector3(1, 1, 1);
        FaceLeftOrIsUp = true;

    }
    #region  other
    //Animation Event  攻击玩家 扣血  但玩家防御力高 不受伤
    void Hit()
    {
        if (attackTarget != null)
        {
            var targetStats = attackTarget.GetComponent<CharacterStats>();
            targetStats.TakeDamage(characterStats, targetStats);
        }
    }

    public void EndNotify()
    {
        //获胜动画
        //停止所有移动
        //停止Agent
        animator.SetBool("Win", true);
        playerDead = true;
        isChase = false;
        isWalk = false;
        attackTarget = null;
    }
    #endregion
}
