using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
///// <summary>
///// 触碰动物 添加item时 生成一个slot 显示在画布上
///// </summary>
public class InventoryManager : MonoBehaviour
{
   public static InventoryManager instance;

    private Inventory myBag;//public切换状态找不到
    private GameObject slotGrid;
    private Slot slotPrefab;
    public Text itemInformation;

    public int CoinNum;
    public int ArrowNum;
    public int SwordNum;

    private void Awake()
    {
        if (instance != null)
            Destroy(this);
        instance = this;

        myBag= Resources.Load<Inventory>("Inventory/Bag/My Bag");
        slotGrid = transform.Find("BagPanel").GetChild(2).gameObject;
        slotPrefab= Resources.Load<Slot>("Inventory/prefab/slot");

    }

    private void OnEnable()
    {
        RefreshItem();
        instance.itemInformation.text = "";
    }

    //获得动物数量
    public  void UpdateNum(string animalTag)
    {
       // Debug.Log("UpdateNum");
        if (animalTag.Equals("Coin"))
        {
            CoinNum++;
        }
        if (animalTag.Equals("Arrow"))
        {
            ArrowNum++;
        }
        if (animalTag.Equals("Sword"))
        {
            SwordNum++;
        }
    }

    public static void UpdateItemInfo(string itemDescription)
    {
        instance.itemInformation.text = itemDescription;
    }


    public static void CreateNewItem(Item item)
    {
        //生成物品预制体
        Slot newItem = Instantiate(instance.slotPrefab, instance.slotGrid.transform.position, Quaternion.identity);
        newItem.gameObject.transform.SetParent(instance.slotGrid.transform);
        //对物品属性进行赋值
        newItem.slotItem = item;
        newItem.slotImage.sprite = item.itemImage;
        newItem.slotNum.text = item.itemHeld.ToString();
    }



    public static void RefreshItem()
    {
        for (int i = 0; i < instance.slotGrid.transform.childCount; i++)
        {
            if (instance.slotGrid.transform.childCount == 0)
                break;
            Destroy(instance.slotGrid.transform.GetChild(i).gameObject);
        }
        for (int i = 0; i < instance.myBag.itemList.Count; i++)
        {
            CreateNewItem(instance.myBag.itemList[i]);
        }
    }

}