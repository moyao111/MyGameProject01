using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Pathfinding;
/// <summary>
/// 敌人追击玩家
/// </summary>
public class EnemyAI : MonoBehaviour
{
    private Transform target;
    public float speed = 200f;
    public float nextWaypointDistance = 3f;//敌人距离一个路标点多近的时候需要向下一个点移动
    private Transform enemyGFX;
    Path path;//当前路径
    int currentWaypoint = 0;//当前路径的需要到的路标点
    bool reachedEndofPath = false;//是否到达目标点
    Seeker seeker;
    Rigidbody2D rb;
    private bool isdead;

    public Transform Target { get => target; set => target = value; }
    public bool Isdead { get => isdead; set => isdead = value; }

    void Start()
    {
        seeker = GetComponent<Seeker>();
        rb = GetComponent<Rigidbody2D>();
        enemyGFX =transform.Find("EnemyGFX");
        target = GameObject.Find("Player").transform;
        InvokeRepeating("UpdatePath", 0f, .5f);//0.5秒生成一次路径
    }

    void UpdatePath()
    {
        if (Isdead) return;
        if (seeker.IsDone())//当前没有在计算路径
            seeker.StartPath(rb.position, target.position, OnPathComplete);//生成一个当前位置到目标的路径，再调用路径完成函数
    }
    void OnPathComplete(Path p)//参数为计算后的路径
    {
        if (!p.error)//路径没出错
            path = p;//设置为当前路径
        currentWaypoint = 0;//从新路径的起点开始移动

    }


    // Update is called once per frame
    void FixedUpdate()
    {
        if (path == null)
            return;
        if (currentWaypoint >= path.vectorPath.Count)//路径上路标点的总数量  
        {
            reachedEndofPath = true;//到达目标点
            return;
        }
        else//移动
        {
            reachedEndofPath = false;
            Vector2 direction = ((Vector2)path.vectorPath[currentWaypoint] - rb.position).normalized;//从当前位置到路标点的向量

            Vector2 force = direction * speed * Time.deltaTime;//移动的力，不依赖游戏速率
            rb.AddForce(force);
            float distance = Vector2.Distance(rb.position, path.vectorPath[currentWaypoint]);//距离当前路径一个路标点的距离
            if (distance < nextWaypointDistance)//
            {
                currentWaypoint++;//向下一个路标点移动
            }

            if (force.x >= 0.01f)//当前刚体的速度rb.velocity.x  换方向
            {
                enemyGFX.localScale = new Vector3(-1f, 1f, 1f);
            }
            else if (force.x <= -0.01f)
            {
                enemyGFX.localScale = new Vector3(1f, 1f, 1f);
            }
      //  TransfromLocal();
        }
      

    }
    public void TransfromLocal()
    {
        if (Isdead) return;
        //Debug.Log("Local");
        if (rb.velocity.x >= 0.01f)//当前刚体的速度rb.velocity.x
        {
                enemyGFX.localScale = new Vector3(-1f, 1f, 1f);
            }
            else if (rb.velocity.x <= -0.01f)
            {
                enemyGFX.localScale = new Vector3(1f, 1f, 1f);
            }
    }



}
