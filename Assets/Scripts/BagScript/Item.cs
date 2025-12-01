using System.Collections;
using System.Collections.Generic;
using UnityEngine;
/// <summary>
/// 背包中的物品  创建后存在ScriptableObject数据库中
/// </summary>
[CreateAssetMenu (fileName ="New Item",menuName = "Bag/New Item")]
//物品属性
public class Item : ScriptableObject
{
    public string itemName;
    public Sprite itemImage;
    public int itemHeld;
    [TextArea]
    public string itemInfo;
    public bool equip;
}
