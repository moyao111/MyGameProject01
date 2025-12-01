using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using Common_TCP;
using UnityEngine.SceneManagement;

public class LoginPanel : MonoBehaviour
{
    private LoginRequest loginRequest;
    private InputField usernamerIF;
    private InputField passwordIF;
    //private Button loginBtn;
    //private Button registerBtn;
    private bool isLoadScene;
    // 
    private void Awake()
    {
        loginRequest = GetComponent<LoginRequest>();
        usernamerIF = transform.Find("UsernameText/InputField").GetComponent<InputField>();
        passwordIF = transform.Find("PasswordText/InputField").GetComponent<InputField>();
        transform.Find("LoginBtn").GetComponent<Button>().onClick.AddListener(OnLoginBtn);
        transform.Find("RegisterBtn").GetComponent<Button>().onClick.AddListener(OnRegisterBtn);
    }
    private void Update()
    {
        if (isLoadScene)
        {
            //加载场景
            SceneManager.LoadScene(01);

            //isLoadChatPanel = false;
            //transform.parent.Find("MainPanel").gameObject.SetActive(true);
            //gameObject.SetActive(false);
            //保存登录成功用户名
            ClientManager.Instance.Username = usernamerIF.text;
        }
    }
    //点击登录界面的登录按钮
    private void OnLoginBtn()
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
        loginRequest.SendRequest(usernamerIF.text, passwordIF.text);
    }

    //点击登录界面的注册按钮
    private void OnRegisterBtn()
    {
        transform.parent.Find("RegisterPanel").gameObject.SetActive(true);
        gameObject.SetActive(false);
    }
    public void OnLoginResponse(ReturnCode returnCode)
    {
       
        if (returnCode.Equals(ReturnCode.Success))
        {
            isLoadScene = true;
            Debug.Log("登录成功");
        }
        else
        {
            Debug.Log("登录失败");

        }
    }
}
