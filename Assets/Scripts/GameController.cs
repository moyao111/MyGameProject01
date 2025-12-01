using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class GameController : MonoBehaviour
{
    public static GameController Instance;
    private Transform mUIRoot;

    private Transform VictoryPanel;
    private Transform DefeatPanel;

    private Transform SliderGreen;//血条
    private Transform HealthBarFront;//血量
    private Vector2 imageSize;//
    private RectTransform rectTransform;//血量组件
    private Text HealthBartext;
    private float health = 301.584f;//当前血量
    private float maxhealth = 301.584f;
    private float lerpSpeed = 1;//插值
    private float maxHealthBartext = 2000;
    private int CureentHealthBartext = 2000;

  // private Transform SliderOrange;//经验条
    private Transform JetpackBarFront;//经验量
    private Vector2 imageSizeOrange;//
    private RectTransform rectTransformOrange;//经验量组件
  //  private Text orangetext;
    private float exp = 0f;//当前经验量
   // private float maxexp = 185.4f;
  //  private float maxorangetext = 100;
   // private int Cureentorangetext = 0;

    public bool isPaused;
    int Exp = 0;//每次不会清空？
    int hp =20;
    // int totalhp = 2;
    public bool isGameOver = false;

    private void Awake()
    {
        Instance = this;
    }

    // Start is called before the first frame update
    void Start()
    {
        Init();
    }
    private void Init()
    {
        //变量初始化
        mUIRoot = GameObject.Find("Canvas").transform;
       VictoryPanel = mUIRoot.Find("VictoryPanel");
       DefeatPanel = mUIRoot.Find("DefeatPanel");
        //血条
        HealthBarFront = GameObject.Find("HealthBarFront").transform;
        rectTransform = HealthBarFront.GetComponent<RectTransform>();//组件   可以直接写上面
        imageSize = rectTransform.sizeDelta;//大小 width height
       
        HealthBartext = mUIRoot.Find("HUD/HealthBar/Text").GetComponent<Text>();
        
        //经验
        JetpackBarFront = GameObject.Find("JetpackBarFront").transform;
         rectTransformOrange = JetpackBarFront.GetComponent<RectTransform>();//组件   可以直接写上面
        imageSizeOrange = rectTransformOrange.sizeDelta;//大小
        //orangetext = SliderOrange.Find("orangetext").GetComponent<Text>();
    }
    private void Update()
    {
        //游戏时间
        // timer += Time.deltaTime;
        rectTransform.sizeDelta = imageSize;
        // cd = timer * 20;
        //imageSize.x = imageSize.x - maxhealth * (health/ maxhealth);// 257 * 5 / 9;//190 上次血量值减一半
        // imageSize.x = health;
        // green.GetComponent<RectTransform>().sizeDelta.x = health;
        imageSize.x = Mathf.Lerp(imageSize.x, health, lerpSpeed * Time.time);//插值运算
                                                                             // SliderGreen.Find("greentext").GetComponent<Text>().text = maxgreentext.ToString();

        rectTransformOrange.sizeDelta = imageSizeOrange;
        // imageSizeOrange.x = exp;
        imageSizeOrange.x = Mathf.Lerp(imageSizeOrange.x, exp, lerpSpeed * Time.time);
        // Debug.Log(count);
    }
    //玩家血量更新  被敌人 调用      面板是被观察者   角色血量是被观察者   那要被外观 实时获取    技能是  也要被  面板获取 冷却时间  
    public void UpdateHp(int update)
    {
        Debug.Log(update);
        if (isGameOver) return;
        // mHearts.GetChild(hp).gameObject.SetActive(false);
        //green.fillAmount = hp / totalhp;
        if (update < 0)
        {
            hp+=update;
            health += maxhealth * update / 20;//血条减1/20少一点
           CureentHealthBartext -= (int)(maxHealthBartext * 1 / 20);
        }
        else if (update > 0)
        {
            if (hp < 2)
            {
                hp++;
                health += maxhealth * 1 / 10;
                CureentHealthBartext += (int)(maxHealthBartext * 1 / 10);
            }
        }
       HealthBartext.text = "" + CureentHealthBartext.ToString() + "/2000";

        if (hp <= 0)
        {
            //游戏结束，作为被观察者，告诉所有观察者，游戏结束了
           // EventCenter.BroadCast(EventNum.GAMEOVER);
            //游戏结束   游戏失败       
            Debug.Log("游戏失败");
            PlayerController.instance.anim.SetBool("Die", true);
            // // GameFacde.Instance.StopSpawn();//停止生成   已经监听了
           // GameFacade.Instance.PlaySound("游戏失败");//输入音频名  返回音频
            //  EndPanel.GetChild(0).GetComponent<Image>().sprite = GameFacde.Instance.LoadSprite("失败(defeat)");
        }
    }
    public void PlayerDie()
    {
            DefeatPanel.gameObject.SetActive(true);
           Soundmanager.instance.GetAudio("游戏失败");
            isGameOver = true;

    }

    //得经验  获胜方法   
    public void UpdateExp(int addExp)
    {

        //if (isGameOver) return;
        ////Debug.Log(addExp);
        //Exp += addExp;// 20/100经验
        //Debug.Log(Exp);
        //exp += maxexp * 1 / 5;//20/100  经验条  159
        //                      //Debug.Log(exp);

        //Cureentorangetext += (int)(maxorangetext * 1 / 5);
        //orangetext.text = "EXP:" + Cureentorangetext.ToString() + "/100";

        ////Debug.Log(Exp);
        //if (Exp >= 100)//得分100
        //{
        //    //游戏胜利
        //    //游戏结束，作为被观察者，告诉所有观察者，游戏结束了
        //    EventCenter.BroadCast(EventNum.GAMEOVER);
        //    //  GameFacde.Instance.StopSpawn();//停止生成
        //    isGameOver = true;
        //    Invoke(nameof(ShowVictory), 1f);
        //    // EndPanel.gameObject.SetActive(true);
        //    // mEndPanel.GetChild(0).GetComponent<Image>().sprite = GameFacde.Instance.LoadSprite("胜利(victory)");
        //}

    }
    //结束调用
    public void OpenVictoryPanel()
    {
        ShowVictory();
        isGameOver = true;
        Soundmanager.instance.GetAudio("游戏胜利");
    }
    private void ShowVictory()
    {
       // GameFacade.Instance.PlaySound("游戏胜利");
        VictoryPanel.gameObject.SetActive(true);

    }

}
