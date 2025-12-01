using System.Collections;
using System.Collections.Generic;
using UnityEngine;
/// <summary>
/// 背包 列表  存物品
/// </summary>
//文件 按钮 创建一个背包 
[CreateAssetMenu(fileName = "New Bag", menuName = "Bag/New Bag")]
//背包属性
public class Inventory : ScriptableObject
{
    public List<Item> itemList = new List<Item>();
}
