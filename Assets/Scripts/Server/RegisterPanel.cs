using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using Common_TCP;

public class RegisterPanel : MonoBehaviour
{
    private RegisterRequest RegisterRequest;
    private InputField usernamerIF;
    private InputField passwordIF;
    //private Button loginBtn;
    //private Button registerBtn;
    private bool isLoadChatPanel;
    // 
    private void Awake()
    {
        RegisterRequest = GetComponent<RegisterRequest>();
        usernamerIF = transform.Find("UsernameText/InputField").GetComponent<InputField>();
        passwordIF = transform.Find("PasswordText/InputField").GetComponent<InputField>();
        transform.Find("RegisterBtn").GetComponent<Button>().onClick.AddListener(OnRegisterBtn);
   
    }
    private void Update()
    {
        if (isLoadChatPanel)
        {
            isLoadChatPanel = false;
            transform.parent.Find("LoginPanel").gameObject.SetActive(true);
            gameObject.SetActive(false);
        }
    }
    //点击登录界面的登录按钮
    private void OnRegisterBtn()
    {
        if (string.IsNullOrEmpty(usernamerIF.text))
        {
            Debug.Log("用户名不能为空");
            return;
        }
        if (string.IsNullOrEmpty(passwordIF.text))
        {
            Debug.Log("密码不能为空");
            return;
        }
        //发送数据给服务器 
        RegisterRequest.SendRequest(usernamerIF.text, passwordIF.text);
    }

    //点击登录界面的注册按钮
    private void OnRegisterBtn2()
    {
        transform.parent.Find("RegisterPanel").gameObject.SetActive(true);
        gameObject.SetActive(false);
    }
    public void OnRegisterResponse(ReturnCode returnCode)
    {

        if (returnCode.Equals(ReturnCode.Success))
        {
            isLoadChatPanel = true;
            Debug.Log("注册成功");
        }
        else
        {
            Debug.Log("注册失败");

        }
    }
}
