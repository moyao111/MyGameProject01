using System.Collections;
using System.Collections.Generic;
using UnityEngine;
/// <summary>
/// 技能速度
/// </summary>
public class BulletControl : MonoBehaviour
{
    //public GameObject enemy;
    void Start() //只调用一次
    { 
        //transform.Translate(Vector3.forward * 3f * Time.deltaTime);//朝向敌人飞行  
        // GameObject.Find("WeaponAudio").GetComponent<WeaponAudio>().PlayBoomSound();
        // enemy = GameObject.FindGameObjectWithTag("Enemy");
    }

    private void OnEnable()//一激活就调用协程
    {
        StartCoroutine(AutoRecycle()); 
    }
    void Update()
    {
        switch (gameObject.name)
        {
            case "AttackSkill"://(Clone)
                transform.Translate(Vector3.forward * 7f * Time.deltaTime);
                break;
            case "TreatSkill":
                transform.Translate(Vector3.forward * 5f * Time.deltaTime);
                break;
            case "BigSkill":
              transform.Translate(Vector3.forward * 15f * Time.deltaTime);//朝向敌人飞行  
                 
                break;
            default:
                break;
        }
               //Destroy(gameObject,7f);//销毁自身
    }
    /// <summary>
    /// 子弹自动回收    
    /// </summary>
    /// <returns></returns>
    IEnumerator AutoRecycle()
    {
        yield return new WaitForSeconds(3);//3秒回收
      //  GameFacade.Instance.RecycleObject(gameObject);
    }
    

}
