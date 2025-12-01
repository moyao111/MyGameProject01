using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.Net.Sockets;
using System.Net;
using Common_TCP;
using System.Text;
using System;

public class ClientManager : MonoBehaviour
{
    public static ClientManager Instance;//单例模式
    public string IP;
    public int PORT;//端口号
    private Socket clientSocket;
    private Message ms = new Message();
    //字典保存我们每个响应事件对应处理的方法
    private Dictionary<ActionCode, BaseRequest> requestDit = new Dictionary<ActionCode, BaseRequest>();
    //当前玩家的用户名
    private string username;

    public string Username { get => username; set => username = value; }

    public int scenceNum=1;
    private float timer;
    private float cd=1;

    private void Awake()
    {
        //避免出现重复的同一个物体
        if (GameObject.Find("ClientManager") != this.gameObject)
            Destroy(this.gameObject);
        //场景切换，不销毁这个对象
        DontDestroyOnLoad(this.gameObject);

        Instance = this;
    }
    private void Update()
    {
        //if (scenceNum == 2)
        //{
        //    timer += Time.deltaTime;
        //    if (timer>cd)
        //    {
        //    GameObject.Find("TimeLine").SetActive(false);
        //        timer = 0;
        //    }
        //}
    }

    void Start()
    {
        //只创建一次套接字
        clientSocket = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);
        clientSocket.Connect(IPAddress.Parse(IP), PORT);

        clientSocket.BeginReceive(ms.Data, ms.StartIndex, ms.RemainSize, SocketFlags.None, ReceiveCallBack, null);
    }

    // Update is called once per frame
    void OnDestroy()
    {
        clientSocket.Close();
    }
    //向服务器发出请求的公用方法
    public void SendRequest(RequestCode requestCode,ActionCode actionCode,string data)
    {
        //把要发送的数据转成字节数组 四个字节
        //实际数据应该是  dataLenth(为了优化粘包问题)+RequestCode(区分请求的操作类型)+RequestCode(操作的事件)+data
        //byte[] byteData=Encoding.UTF8.GetBytes("123");
        byte[] byteData=Message.PackData(requestCode,actionCode,data);
        clientSocket.Send(byteData);
       // Debug.Log("数据发送成功"+data);
        Debug.Log(((int)requestCode).ToString()+((int)actionCode).ToString() + data);

    }
    //接收消息的回调函数  参数需要引入命名空间 using System
    private void ReceiveCallBack(IAsyncResult ar)
    {
        int count = clientSocket.EndReceive(ar);//接收到服务器一次的长度
        ms.ReadMessage(count,OnProcessMessage);
        //递归
        clientSocket.BeginReceive(ms.Data, ms.StartIndex, ms.RemainSize, SocketFlags.None, ReceiveCallBack, null);
    }
    //作为解析数据的委托
    private void OnProcessMessage(ActionCode actionCode, string data)
    {
        Debug.Log("接收到数据" + data);//来自服务器的响应
        //把得到的请求数据，分发给不同的Request响应  TODO..
        BaseRequest baseRequest;
        requestDit.TryGetValue(actionCode, out baseRequest);
        baseRequest.OnResponse(data);
    }
    //在每个Request里面添加和移除
    public void AddRequest(ActionCode actionCode,BaseRequest baseRequest)
    {
        requestDit.Add(actionCode, baseRequest);
    }
    public void RemoveRequest(ActionCode actionCode)
    {
        requestDit.Remove(actionCode);
    }
}
