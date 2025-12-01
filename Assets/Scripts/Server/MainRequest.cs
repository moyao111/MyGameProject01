using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Common_TCP;
public class MainRequest : BaseRequest
{
    private MainPanel mainPanel;
    // 要在Awake初始化后面  ?
    void Start()
    {
        //继承可以用父类的字段
        requestCode = RequestCode.Chat;
        actionCode = ActionCode.HandleChat;
        ClientManager.Instance.AddRequest(actionCode, this);
        mainPanel = GetComponent<MainPanel>();
    }
    private void OnDestroy()
    {
        ClientManager.Instance.RemoveRequest(actionCode);
    }
    //发送请求
    public void SendRequest(string data)
    {
        //通过ClientManager发送登录请求  TODO..
        ClientManager.Instance.SendRequest(requestCode, actionCode, data);
    }
    //登录请求的响应处理
    public override void OnResponse(string data)
    {
        base.OnResponse(data);
        //  Debug.Log("接收到数据" + (int.Parse(data)));
        //  mainPanel.OnLoginResponse((ReturnCode)(int.Parse(data)));
        mainPanel.OnResponse(data);
    }
}
