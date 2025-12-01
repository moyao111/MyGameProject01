using System.Collections;//那年我双手抱头不知被判了多久
using System.Collections.Generic;
using UnityEngine;
using TMPro;
/// <summary>
/// 一键操作UI依赖对象
/// </summary>

public class EditorDepend : MonoBehaviour
{
	[Header("操作UI毛锚点的根节点")]
	public GameObject UIRoot;


	[Header("更换TMP字体的根节点")]
	public GameObject UITMPFountRoot;
	[Header("更换的TMP字体")]
	public TMP_FontAsset TMPFontAsset;

	[Header("更换普通字体的根节点")]
	public GameObject UICommonFountRoot;
	[Header("更换的普通字体")]
	public Font CommonFontAsset;

	[Header("设置回普通字体的根节点")]
	public GameObject UIReplaceRoot;
}
