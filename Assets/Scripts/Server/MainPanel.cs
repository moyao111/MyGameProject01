using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class MainPanel : MonoBehaviour
{
    public GameObject TextPrefab;//对话框的预设
    public Transform ParentTra;//对话框生成的父物体
    public InputField MessageIF;//输入框内容
    public ScrollRect scrollRect;//更新对话滑动条到最新的位置

    private MainRequest mainRequest;

    bool isSendInfo = false;//是否要同步聊天内容的条件，转到主线程处理
    string data;//临时变量，保存服务器发来的数据，转到主线程处理
    private void Start()
    {
        mainRequest = GetComponent<MainRequest>();
    }
    private void Update()
    {
        if (isSendInfo)
        {
            isSendInfo = false;
            string[] str = data.Split('|');
            //判断服务器发来的数据是不是当前用户，避免重复发送消息
            if (ClientManager.Instance.Username.Equals(str[0])) return;
            //如果不相等，同步消息
            UpdateMessage(str[0], str[1]);
        }

        if (Input.GetKeyDown(KeyCode.Return))
        {
            if (string.IsNullOrEmpty(MessageIF.text)) return;
            UpdateMessage(ClientManager.Instance.Username, MessageIF.text);
            //发到服务器同步
            mainRequest.SendRequest(ClientManager.Instance.Username + "|" + MessageIF.text);
        }       

    }
    private void UpdateMessage(string username,string info)
    {
        //当前客户端生成
        //Instantiate(TextPrefab, ParentTra).GetComponent<Text>().text =
        //    ClientManager.Instance.Username + ":" + MessageIF.text;
        Instantiate(TextPrefab, ParentTra).GetComponent<Text>().text =username + ":" + info;
        //开启协程更新滑动条位置
        StartCoroutine(nameof(ScrollToBottom));
    }
    //控件写入需要等待一帧时间才能更新  协程等待一帧
    IEnumerator ScrollToBottom()
    {
        yield return null;
         //生成对话之后，更新滑动条位置
         scrollRect.verticalNormalizedPosition = 0;
    }
    //处理聊天内容同步响应
    public void OnResponse(string data)
    {
        isSendInfo = true;
        this.data = data;
    }
}
