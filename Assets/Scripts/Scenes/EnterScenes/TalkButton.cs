using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TalkButton : MonoBehaviour
{
    private GameObject Button;
    private Transform mUIRoot;
    private GameObject talkUI;

    private void Start()
    {
        Button = transform.GetChild(0).gameObject;
        mUIRoot = GameObject.Find("TalkCanvas").transform;
        talkUI = mUIRoot.Find("Panel").gameObject;
    }
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.tag == "Player")
        {
            Button.SetActive(true);
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.tag == "Player")
        {
            Button.SetActive(false);
        }
    }

    private void Update()
    {
        if (Button.activeSelf && Input.GetKeyDown(KeyCode.R))//没有离开并按下R键  打开对话面板
        {
            Soundmanager.instance.GetAudio("聊天卷轴纽");
            talkUI.SetActive(true);
        }
    }

}
