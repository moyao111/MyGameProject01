using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
///// <summary>
///// 背包ui格预制体属性
///// </summary>
public class Slot : MonoBehaviour
{
    public Item slotItem;
    public Image slotImage;
    public Text slotNum;

    public void ItemOnClick()
    {
        InventoryManager.UpdateItemInfo(slotItem.itemInfo);
    }
}

