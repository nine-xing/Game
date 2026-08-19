using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ItemDBManger : MonoBehaviour
{
   public static ItemDBManger Instance {  get; private set; }

    public ItemDBSO itemDB;
    void Start()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(this.gameObject);return;
        }
        Instance = this;
    }
public ItemSO GetRandomItem()
    { 
     int randomIndex = Random.Range(0,itemDB.itemlist.Count);
     return itemDB.itemlist[randomIndex];
    }
}
