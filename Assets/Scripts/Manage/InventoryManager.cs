using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static UnityEditor.Progress;

public class InventoryManager : MonoBehaviour
{
   public static InventoryManager Instance { get; private set; }
    private void Awake()
    {
        if(Instance != null && Instance != this)
        {
            Destroy(gameObject);return;
        }
        Instance = this;
    }
    public List<ItemSO> itemList;
    public ItemSO defaultWeapon;

   IEnumerator Start()//协程等1s在继续调用
    {
        yield return new WaitForSeconds(1);
        AddItem(defaultWeapon);
    }

    public void AddItem(ItemSO item)
    {
        itemList.Add(item);//捡起物品
        InventoryUI.Instance.AddItem(item);
    }
    public void RemovItem(ItemSO itemSO)
    {
        itemList.Remove(itemSO);
    }
}
