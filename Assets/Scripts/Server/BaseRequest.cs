using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Common_TCP;
/// <summary>
/// 所有Request共有的父类
/// 继承的目的主要是在处理服务器响应的时候，作为数据类型保存在字典里，用来分发处理事件
/// </summary>
public class BaseRequest : MonoBehaviour
{
    //只能在子类里面使用
    protected RequestCode requestCode;//向服务器发送请求的操作代码
    protected ActionCode actionCode;//处理服务器响应的事件代码
    //虚函数可以不继承
    public virtual void SendRequest() { }//发送请求给服务器
    public virtual void OnResponse(string data) { }//处理服务器的响应

}
