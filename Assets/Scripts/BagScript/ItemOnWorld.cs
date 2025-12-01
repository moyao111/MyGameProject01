using System.Collections;
using System.Collections.Generic;
using UnityEngine;
///// <summary>
/////碰到玩家 把物品存放进背包 列表    挂载到动物上
///// </summary>
public class ItemOnWorld : MonoBehaviour
{
    private Item thisItem;
    private Inventory playerInventory;
    //public int Num;

    private void Awake()
    {
       // Debug.Log(this.gameObject.name);
        thisItem = Resources.Load<Item>("Inventory/Items/"+this.gameObject.name);
        playerInventory = Resources.Load<Inventory>("Inventory/Bag/My Bag");
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
           // Debug.Log("OnCollision");
            AddNewItem();
            Destroy(gameObject);

            if (this.gameObject.CompareTag("Sword"))
            {
            PlayerController.instance.canSword = true;
            }
            if (this.gameObject.CompareTag("Arrow"))
            {
                PlayerController.instance.canArrow = true;
            }
            // Debug.Log(this.gameObject.tag);
            InventoryManager.instance.UpdateNum(this.gameObject.tag);
        }
        
    }
    //把item添加到背包当中  添加数量  
    public void AddNewItem()
    {
        if (!playerInventory.itemList.Contains(thisItem))
        {
            playerInventory.itemList.Add(thisItem);
            //Debug.Log("Add");
            //InventoryManager.CreateNewItem(thisItem);
            // Debug.Log("Create");
        }
        else
        {
            thisItem.itemHeld += 1;
        }
        InventoryManager.RefreshItem();
    }

}