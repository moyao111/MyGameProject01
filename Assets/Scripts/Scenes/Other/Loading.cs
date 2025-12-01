using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class Loading : MonoBehaviour
{
    private Image mLoading;//加载的进度条
    private Text mLoadNumber;
    float WaitTime = 0;//和进度绑定的时间 实时的读条
    float AllTime = 100;//等待的总时间

    public  void Start()
    {
        //mUIRoot = GameObject.Find("Canvas").transform;
        //mLoading = mUIRoot.GetChild(0).Find("Loading").GetComponent<Image>();
        //mLoadNumber = mUIRoot.GetChild(0).Find("LoadNumber").GetComponent<Text>();
        mLoading = GameObject.Find("Loading").GetComponent<Image>();//获取画组件
        mLoadNumber = GameObject.Find("LoadNumber").GetComponent<Text>();
    }

    public  void Update()
    {
        WaitTime += Time.deltaTime * 10;//游戏时间加快    会报空 时间对不上
        mLoading.fillAmount = WaitTime / AllTime;
        mLoadNumber.text = "Loading... " + ((int)WaitTime).ToString() + "%";
        if (WaitTime >= AllTime)
        {
            SceneManager.LoadScene(02);
        }
    }
}
