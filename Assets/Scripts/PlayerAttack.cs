using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerAttack : MonoBehaviour
{
    public int damage;
    public float startTime;
    public float time;

    private new Collider2D collider2D;
    private Animator anim;

    // Start is called before the first frame update
    void Start()
    {
        anim = GameObject.FindGameObjectWithTag("Player").GetComponent<Animator>();
        collider2D = GetComponent<Collider2D>();
    }

    // Update is called once per frame
    void Update()
    {
        //if (!PlayerController.instance.canSword)
        //{
        //    return;
        //}
        Attack();
    }
    void Attack()
    {
        if (GameController.Instance.isPaused)
        {
            return;
        }
        if (Input.GetMouseButton(0))//按下按钮
        {
            PlayerController.instance.Attack();
            StartCoroutine(StartAttack());
        }
        //if (Input.GetKeyDown(KeyCode.Q))
        //{
        //    PlayerController.instance.Skill();

        //}
    }
    IEnumerator StartAttack()
    {
      //  Debug.Log(collider2D.enabled);
        yield return new WaitForSeconds(startTime);//等待0.25秒
        collider2D.enabled = true;
            StartCoroutine(disableHitBox());
    }
    IEnumerator disableHitBox()
    {
        yield return new WaitForSeconds(time);//等待0.1秒
        collider2D.enabled = false;
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.gameObject.CompareTag("Enemy"))
        {
            if (collision.gameObject.name == "A*Enemies")
            {
                //Debug.Log(1);
               collision.gameObject.transform.GetChild(0).GetComponent<CharacterStats>().TakeDamage2(2);
            }
            else
            {
            collision.GetComponent<CharacterStats>().TakeDamage2(2);

            }
        }
    }

}
