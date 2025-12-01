using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class UIManager : MonoBehaviour
{
    private Transform ChatPanel;
    private Button Btn_OPenChat;
    private Button Btn_CloseChat;
    private Transform mUIRoot;
    private Button ReturnMuen;
    private Button ExitGame;
    private Transform TipPanel;
    private Text TipText;
    private Button Btn_Sure;

    private bool isLoadChatPanel;
    private Button Pausedbtn;
    private GameObject PausePanel;
    private Button Startbtn;

    public bool isPaused;
    private PlayableDirector playableDirector;
    
    // 
    // Start is called before the first frame update
    void Start()
    {
        ChatPanel = transform.Find("ChatPanel");
        Btn_OPenChat = transform.Find("Btn_Openchat").GetComponent<Button>();
        mUIRoot = GameObject.Find("Canvas").transform;
        TipPanel = mUIRoot.Find("TipPanel");
        TipText = TipPanel.Find("TipText").GetComponent<Text>();
        Btn_Sure = TipPanel.Find("Btn_Sure").GetComponent<Button>();
        Btn_OPenChat.onClick.AddListener(() =>
        {
            Soundmanager.instance.GetAudio("鼠标点击2");
            ChatPanel.gameObject.SetActive(true);
        });
        ReturnMuen = mUIRoot.Find("ReturnMuen").GetComponent<Button>();
        ExitGame = mUIRoot.Find("ExitGame").GetComponent<Button>();
        Pausedbtn = mUIRoot.Find("Pause").GetComponent<Button>();
        PausePanel = mUIRoot.Find("PausePanel").gameObject;
        Startbtn = mUIRoot.Find("Start").GetComponent<Button>();
        if(SceneManager.GetActiveScene().buildIndex != 1)
        playableDirector = GameObject.Find("TimeLine").GetComponent<PlayableDirector>();

        //Btn_CloseChat.onClick.AddListener(() =>
        //{
        //    ChatPanel.gameObject.SetActive(false);

        //});
        ReturnMuen.onClick.AddListener(() =>
        {
            // Debug.Log(1);
            //返回菜单，返回开始界面       退出登录
            Soundmanager.instance.GetAudio("鼠标点击2");//鼠标点击2
            TipPanel.gameObject.SetActive(true);
            TipText.text = "Are you sure  log out?";
            Btn_Sure.onClick.AddListener(() =>
            {
                Soundmanager.instance.GetAudio("按钮类4");
                SceneManager.LoadScene(0);
            });
        });

        ExitGame.onClick.AddListener(() =>
        {
            Soundmanager.instance.GetAudio("鼠标点击2");
            //Debug.Log(2);
            TipPanel.gameObject.SetActive(true);
            TipText.text = "Are you sure   Exit Game?";

           

            Btn_Sure.onClick.AddListener(() =>
            {
                Soundmanager.instance.GetAudio("按钮类4");//声音太大
                //退出游戏
#if UNITY_EDITOR
                UnityEditor.EditorApplication.isPlaying = false;//编辑模式退出
#else
            Application.Quit();//应用程序里面退出
#endif
            });
        });
        Pausedbtn.onClick.AddListener(() =>
        {
            GameController.Instance.isPaused = true;
            Pausedbtn.gameObject.SetActive(false);
            Startbtn.gameObject.SetActive(true);
            PausePanel.SetActive(true);
           Soundmanager.instance.audioSource.Pause();
           Soundmanager.instance.BGMSource.Pause();
            Time.timeScale = 0;

        });
        Startbtn.onClick.AddListener(() =>
        {
            GameController.Instance.isPaused = false;
            Pausedbtn.gameObject.SetActive(true);
            Startbtn.gameObject.SetActive(false);
            PausePanel.SetActive(false);
            Soundmanager.instance.audioSource.Play();
            Soundmanager.instance.BGMSource.Play();

            Time.timeScale = 1;
        });

    }
    public void CloseShound()
    {
        Soundmanager.instance.GetAudio("鼠标点击2");
    }
    // Update is called once per frame
    void Update()
    {
        if (isLoadChatPanel)
        {
            
        }
      //  if (ClientManager.Instance.scenceNum==2)
        {
           // PlayableDirector.sto
        }
    }
}
