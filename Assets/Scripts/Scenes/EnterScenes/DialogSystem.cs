using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class DialogSystem : MonoBehaviour
{
    [Header("UI组件")]
    public Text textLabel;
    public Image faceImage;

    [Header("文本文件")]
    public TextAsset textFile;//text文件类型
    public int index;//列表行索引
    public float textSpeed;//字显示速度

    [Header("头像")]
    public Sprite face01;
    public Sprite face02;

    private bool textFinished;
    private bool cancelTyping;//取消打字


    List<string> textList = new List<string>();

    private void Awake()//换成Awake
    {
        GetTextFormFile(textFile);
    }
    //对话框一激活就显示第一句话    OnEnable会在Start之前调用
    private void OnEnable()
    {
        //textLabel.text = textList[index];
        //index++;
        textFinished = true;
        StartCoroutine(SetTextUI());
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.R) && index == textList.Count)
        {
            gameObject.SetActive(false);
            index = 0;
            return;
        }
        //按r下一句
        //if (Input.GetKeyDown(KeyCode.R)&&textFinished)
        //{
        //    //textLabel.text = textList[index];//显示当前行的所有文字
        //    //index++;
        //    StartCoroutine(SetTextUI());//ctrl 点击 查看详情
        //}

        if (Input.GetKeyDown(KeyCode.R))
        {
            if (textFinished&&!cancelTyping)
            {
                StartCoroutine(SetTextUI());
            }
            else if (!textFinished&&!cancelTyping)//没打完  就取消
            {
                cancelTyping = true;
            }
            //else if (!textFinished )//没打完  就取消  我不理解
            //{
            //    cancelTyping = !cancelTyping;//按两次变回
            //}
        }

    }

    /// <summary>
    /// 切割所有文本 放到列表里面
    /// </summary>
    /// <param name="file"></param>
    private void GetTextFormFile(TextAsset file)
    {
        textList.Clear();//清空列表
        index = 0;

        //按换行字符切割文本成几个数据  存储到字符串数组里面
        var lineDate = file.text.Split('\n');

        foreach (var line in lineDate)
        {
            textList.Add(line);
        }
    }

    /// <summary>
    /// 间隔显示当前行的每个字  行数增加
    /// </summary>
    /// <returns></returns>
    private IEnumerator SetTextUI()
    {
        textFinished = false;
        textLabel.text = "";//清空

        switch (textList[index])//比if else 更可读 易增加
        {
            case "A":
                faceImage.sprite = face01;
                index++;
                break;
            case "B":
                faceImage.sprite = face02;
                index++;
                break;
        }

        //遍历这一行的每个字 显示出来
        //textList[index]每一行 
        //for (int i = 0; i <textList[index].Length; i++)
        //{
        //    textLabel.text += textList[index][i];

        //    yield return new WaitForSeconds(textSpeed);//挂起后面代码 先执行前面的 挂个0.1秒
        //    //协程套协程
        //}
        //for循环 不容易打破

        int letter = 0;
        while(!cancelTyping&&letter<textList[index].Length-1)
        {
            textLabel.text += textList[index][letter];
            letter++;
            yield return new WaitForSeconds(textSpeed);
        }
        textLabel.text = textList[index];
        cancelTyping = false;//不取消打字
        textFinished = true;
        index++;
    }

}
