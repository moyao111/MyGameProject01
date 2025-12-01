using System.Collections;//那年我双手抱头不知被判了多久
using System.Collections.Generic;
using UnityEngine;
using UnityEditor;
using System;
using TMPro;
using UnityEngine.UI;
/// <summary>
/// 这里面放的是吴志磊自己写的UI编辑器工具
/// </summary>

public class WZLTool : MonoBehaviour
{
    #region 初始化依赖

    private static EditorDepend dependent;//依赖对象 用来放要操作的对象
    [MenuItem("WZLTool/UI/初始化依赖对象")]
	public static void InitDependent()
    {
        if (FindObjectOfType<EditorDepend>())
        {
            dependent = FindObjectOfType<EditorDepend>();
            Debug.Log("小天才工具依赖初始化完成，请在EditorDepend中添加你要操作的对象");
            return;
        }

        GameObject newDependent =  new GameObject();
        newDependent.name = "EditorDepend";
        dependent = newDependent.AddComponent<EditorDepend>();
        Debug.Log("小天才工具依赖初始化完成，请在EditorDepend中添加你要操作的对象");
    }
    #endregion

    #region 自动设置好锚点
    [MenuItem("WZLTool/UI/自动设置全部UI的锚点")]
    public static void AutoAnchors()
    {
        
        TraverseSetChild(dependent.UIRoot, AutoAnchors);
    }
    /// <summary>
    /// 设置锚点的位置
    /// </summary>
    /// <param name="setui">要设置的UI</param>
    private static void AutoAnchors(GameObject setui)
    {
        #region 知识说明
        //localPosition[本地位置点](0,0)是父对象中心点的位置 默认在父对象的中心
        //锚点是一个比例点值是在0到1之间 Min是左下的锚点  Max是右上的锚点 (0,0)是父对象的左下点
        #endregion

        //获取自己和父对象的信息
        RectTransform self = setui.GetComponent<RectTransform>();
        RectTransform parent = setui.transform.parent.GetComponent<RectTransform>();
        //获取自己和父对象的画布大小
        Rect selfRec = self.rect;
        Rect parentRec = parent.rect;

        Vector2 prePoint = self.localPosition;//自己之前的位置
        
        //自己中心点相对坐下角的位置
        Vector2 centerPosition = new Vector2(prePoint.x+(parentRec.width)/2,prePoint.y+(parentRec.height)/2);

        //这是锚点在中心点的时锚点的两个值
        Vector2 AnchorsMin = new Vector2(centerPosition.x / parentRec.width, centerPosition.y / parentRec.height);
        Vector2 AnchorsMax = new Vector2(centerPosition.x / parentRec.width, centerPosition.y / parentRec.height);

        //设置锚点的偏移量 子物体的宽度比父物体的宽度除以2
        AnchorsMin.x -= (selfRec.width / parentRec.width) / 2;
        AnchorsMin.y -= (selfRec.height / parentRec.height) / 2;
        AnchorsMax.x += (selfRec.width / parentRec.width) / 2;
        AnchorsMax.y += (selfRec.height / parentRec.height) / 2;

        self.anchorMin = AnchorsMin;
        self.anchorMax = AnchorsMax;
        //设置回之前图片的大小
        self.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, selfRec.width);
        self.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, selfRec.height);

        //把图片设置回之前的位置
        self.localPosition = prePoint;
    }
    #endregion

    #region 自动更换全部高级字体
    [MenuItem("WZLTool/UI/设置TMP字体")]
    public static void AutoTMPFount()
    {
        TraverseSetChild(dependent.UITMPFountRoot, AutoTMPFount);
    }
    private static void AutoTMPFount(GameObject selffount)
    {
        TMP_Text tMP_Text = selffount.GetComponent<TMP_Text>();
        if (tMP_Text != null)
        {
            tMP_Text.font = dependent.TMPFontAsset;
        }
    }
    #endregion

    #region 自动更换全部普通字体
    [MenuItem("WZLTool/UI/设置普通字体")]
    public static void AutoFount()
    {
        TraverseSetChild(dependent.UICommonFountRoot, AutoFount);
    }
    private static void AutoFount(GameObject selffount)
    {
        Text text = selffount.GetComponent<Text>();
        if (text != null)
        {
            text.font = dependent.CommonFontAsset;
        }
    }
    #endregion

    #region 把所有的高级的字体变成普通的字体
    [MenuItem("WZLTool/UI/把TMP字体转化成普通字体")]
    private static void AutoTMPFountToFount()
    {
        TraverseSetChild(dependent.UIReplaceRoot, Replace);
    }

    private  static void Replace(GameObject root)
    {
        Component[] allComponent = root.GetComponents<Component>();
        for (int i = 0; i < allComponent.Length; i++)
        {
            if (allComponent[i].GetType().ToString() == "TMPro.TextMeshProUGUI")
            {
                string value = ((TMP_Text)allComponent[i]).text;//获取之前的字体内容
                Color color = ((TMP_Text)allComponent[i]).color;//获取之前字体的颜色

                DestroyImmediate(allComponent[i]);//删除自己身上的高级GUI组件
                Text text = root.AddComponent<Text>();//加上自己的普通组件
                
                text.text = value;//把之前组件上面的内容赋值到新的组件身上
                text.color = color;
                text.resizeTextForBestFit = true;
                text.alignment = TextAnchor.MiddleLeft;//字体位置
            }
        }
    }
    #endregion



    /// <summary>
    /// 遍历处理所有的子对象
    /// </summary>
    /// <param name="root"> 根节点</param>
    /// <param name="method">处理方法</param>
    private static void TraverseSetChild(GameObject root,Action<GameObject> method)
    {
        method(root);//处理好自己开始处理子类
        foreach (Transform child in root.transform)//深度遍历处理子类
        {
            method(child.gameObject);
            if (child.childCount>0)
            {
                TraverseSetChild(child.gameObject, method);
            }
        }
    }
}
