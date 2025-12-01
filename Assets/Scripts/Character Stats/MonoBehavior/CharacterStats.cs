using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
/// <summary>
/// 角色信息  敌人
/// </summary>
public class CharacterStats : MonoBehaviour
{
    //模板数据
   // public CharacterData_SO templateData;

    public CharacterData_SO characterData;

    public AttackData_SO attackData;

    [HideInInspector]//不显示
    public bool isCritical;//暴击率

    private Transform SliderGreen;//血条
    private Transform HealthBarFront;//血量
    private Vector2 imageSize;//
    private RectTransform rectTransform;//血量组件
                                        //  private Text HealthBartext;
    //private float health;//当前血量
    private float maxhealth=150f ;
    private float lerpSpeed = 1;//插值

    public float flashtime=0.2f;
    private SpriteRenderer sr;
    private Color orginalColor;

    private ParticleSystem Boold;
   // private float timer;
   // private float cd = 2;

    public int MaxHealth
    {
        get { if (characterData != null) return characterData.maxHealth; else return 0; }
        set { characterData.maxHealth = value; }
    }

    public int CurrentHealth
    {
        //get { if (characterData != null) return characterData.currentHealth; else return 0; }
        //set { characterData.currentHealth = value; }  
        get { if (characterData != null) return characterData.currentHealth; else return 0; }
        set { characterData.currentHealth = value; }
    }
    public int BaseDefence
    {
        get { if (characterData != null) return characterData.baseDefence; else return 0; }
        set { characterData.baseDefence = value; }
    }
    public int CurrentDefence
    {
        get { if (characterData != null) return characterData.currentDefence; else return 0; }
        set { characterData.currentDefence = value; }
    }
    
    private void Awake()
    {
        CurrentHealth = MaxHealth;
        //if (templateData != null)
        //{
        //    characterData = Instantiate(templateData);
        //}
    }
    private void Start()
    {
        sr = GetComponent<SpriteRenderer>();
        orginalColor = sr.color;
        if (gameObject.tag== "Enemy")
        {
        //血条
        SliderGreen = transform.Find("EnemyCanvas").transform;
        HealthBarFront=SliderGreen.GetChild(1).transform;
        rectTransform = HealthBarFront.GetComponent<RectTransform>();//组件   可以直接写上面
        imageSize = rectTransform.sizeDelta;//大小 width height
         Boold = transform.GetChild(3).GetComponent<ParticleSystem>();
        }


       // HealthBartext = mUIRoot.Find("HUD/HealthBar/Text").GetComponent<Text>();
    }
    private void Update()
    {
        if (gameObject.tag == "Enemy")
        {
            //SliderGreen.LookAt(new Vector3(0, 180, 0));
            transform.rotation = Quaternion.Euler(0, 180, 0);
            rectTransform.sizeDelta = imageSize;
            imageSize.x = Mathf.Lerp(imageSize.x, 150*CurrentHealth/MaxHealth, lerpSpeed * Time.time);//插值运算
        }
    }

  
    
    public void TakeDamage2(int damage)
    {
        CurrentHealth -= damage;
        FlashColor(flashtime);
        Boold.Play();
        // CurrentHealth = Mathf.Max(CurrentHealth - 1, 0);
        // Debug.Log(CurrentHealth);
        if (CurrentHealth<=0)
        {
            //EnemyController.instance.Gethit();
            // EnemyController.instance.Jumpon();
            if (gameObject.name== "EnemyGFX")
            {
                Destroy(gameObject.transform.parent.gameObject);
            }
            else
            {
                Destroy(gameObject);

            }
        }
       
    }
    void FlashColor(float time)
    {
        sr.color = new Color32(189, 81, 90, 255);
        Invoke("ResetColor", time);
    }
    void ResetColor()
    {
        sr.color = orginalColor;
        Boold.Stop();
    }

    #region Character Combat
    /// <summary>
    /// 
    /// </summary>
    /// <param name="attacker"></param>
    /// <param name="defener"></param>
    public void TakeDamage(CharacterStats attacker, CharacterStats defener)
    {
        int damage = Mathf.Max(attacker.CurrentDamage() - defener.CurrentDefence, 0);//伤害减防御力
        CurrentHealth = Mathf.Max(CurrentHealth - damage, 0);

        if (isCritical)
        {
            defener.GetComponent<Animator>().SetTrigger("Hit");
        }
        //TODO:Update UI
        //TODO:经验update
    }

    private int CurrentDamage()
    {
        float coreDamage = UnityEngine.Random.Range(attackData.minDamge, attackData.maxDamge);//随机伤害

        if (isCritical)
        {
            coreDamage *= attackData.criticalMultiplier;
            Debug.Log("暴击！" + coreDamage);

        }
        return (int)coreDamage;
    }
    #endregion
}
