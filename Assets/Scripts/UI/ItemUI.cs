using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using static UnityEditor.Progress;

public class ItemUI : MonoBehaviour
{
    public Image iconImage;
    public TextMeshProUGUI nameText;
    public TextMeshProUGUI TypeText;

    private ItemSO itemSO;
    private ItemUI itemUI;
    public void InitItem(ItemSO itemSO)
    {
        this.itemSO = itemSO;
        this.itemUI = itemUI;

        string type = "";
        switch (itemSO.itemType)
        {
            case ItemType.weapon:
                type = "武器"; break;
            case ItemType.Consumabe:
                type = "可消耗品"; break;
        }

        iconImage.sprite = itemSO.icon;
        nameText.text = itemSO.name;
        TypeText.text = type; 
        this.itemSO = itemSO;//保存对象
    }
    public void OnClick()
    {
        InventoryUI.Instance.OnItemClick(itemSO,this);
    }
}
