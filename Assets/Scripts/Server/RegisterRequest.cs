using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Common_TCP;
public class RegisterRequest : BaseRequest
{
    private RegisterPanel registerPanel;
    // 要在Awake初始化后面  ?
    void Start()
    {
        //继承可以用父类的字段
        requestCode = RequestCode.User;
        actionCode = ActionCode.Register;
        ClientManager.Instance.AddRequest(actionCode, this);
        registerPanel = GetComponent<RegisterPanel>();
    }
    private void OnDestroy()
    {
        ClientManager.Instance.RemoveRequest(actionCode);
    }
    //发送请求
    public void SendRequest(string username, string password)
    {
        string data = username + "," + password;
        //通过ClientManager发送登录请求  TODO..
        ClientManager.Instance.SendRequest(requestCode, actionCode, data);
    }
    //登录请求的响应处理
    public override void OnResponse(string data)
    {
        base.OnResponse(data);
     //   Debug.Log("接收到数据" + (int.Parse(data)));
        registerPanel.OnRegisterResponse((ReturnCode)(int.Parse(data)));

    }
}
