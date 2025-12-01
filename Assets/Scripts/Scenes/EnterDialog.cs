using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnterDialog : MonoBehaviour
{
    private Transform enterDialog;
    private Transform mUIRoot;
    // Start is called before the first frame update
    void Start()
    {
        mUIRoot = GameObject.Find("Canvas").transform;
        enterDialog = mUIRoot.Find("EnterNext");
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.tag=="Player")
        {
            enterDialog.gameObject.SetActive(true);
        }
    }
    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.tag == "Player")
        {
            enterDialog.gameObject.SetActive(false);
        }
    }
}
