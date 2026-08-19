using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class playerpick : MonoBehaviour
{
    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.tag == Tag.INTERACTABLE)
        {
            pickableObjeckct po = collision.gameObject.GetComponent<pickableObjeckct>();

            if (po != null )
            {
                InventoryManager.Instance.AddItem(po.itemSO);
                Destroy(po.gameObject);
            }
        }
    }
}
