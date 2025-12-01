using System.Collections;
using System.Collections.Generic;
using UnityEngine;
/// <summary>
/// 移动的障碍物
/// </summary>
public class MovePlatform : MonoBehaviour
{
    private Rigidbody2D rb;
    private Transform leftOrToppoint, rightOrButtompoint;
    public float Speed, JumpForce;
    private float leftxOrTopY, rightxOrButtomy;

    private bool FaceLeftOrIsUp = true;
    // Start is called before the first frame update
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        //巡航点
        leftOrToppoint = gameObject.transform.GetChild(3);
        rightOrButtompoint = gameObject.transform.GetChild(4);
        //transform.DetachChildren(); //断开与子物体连接
        //左右上下判断
        if (gameObject.name == "Mobile platformLe")
        {
            leftxOrTopY = leftOrToppoint.position.x;
            rightxOrButtomy = rightOrButtompoint.position.x;
        }
        else if (gameObject.name == "Mobile platformUp")
        {
            leftxOrTopY = leftOrToppoint.position.y;
            rightxOrButtomy = rightOrButtompoint.position.y;

        }
        Destroy(leftOrToppoint.gameObject);
        Destroy(rightOrButtompoint.gameObject);
    }


    void Update()
    {
        if (FaceLeftOrIsUp)//面向左侧或上侧
        {
            switch (gameObject.name)
            {
                case "Mobile platformLe":
                    rb.velocity = new Vector2(-Speed, rb.velocity.y);
                    if (transform.position.x < leftxOrTopY)
                    {
                        //  transform.localScale = new Vector3(-1, 1, 1);
                        FaceLeftOrIsUp = false;
                    }
                    break;
                case "Mobile platformUp":
                    rb.velocity = new Vector2(rb.velocity.x, Speed);
                    if (transform.position.y > leftxOrTopY)
                    {
                        FaceLeftOrIsUp = false;
                    }
                    break;
            }
            }
        else
            {
            switch (gameObject.name)
            {
                case "Mobile platformLe":
                    rb.velocity = new Vector2(Speed, rb.velocity.y);
                    if (transform.position.x > rightxOrButtomy)
                    {
                        // transform.localScale = new Vector3(1, 1, 1);
                        FaceLeftOrIsUp = true;
                    }
                    break;
                case "Mobile platformUp":
                    rb.velocity = new Vector2(rb.velocity.x, -Speed);
                    if (transform.position.y < rightxOrButtomy)
                    {
                        FaceLeftOrIsUp = true;
                    }
                    break;
            }
           
            }

        }
    }
