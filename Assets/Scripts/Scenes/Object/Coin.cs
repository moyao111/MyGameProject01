using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Coin : MonoBehaviour
{
    //¶¯»­ÊÂ¼þ
    public void Death()
    {
       // FindObjectOfType<PlayerController>().CoinCount();
        Destroy(gameObject);
    }
}
