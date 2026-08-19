using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class player : MonoBehaviour
{
    private PlayerAttack playerAttack;
    private PlayerProperty playerProperty;
    private void Start()
    {
        playerAttack = GetComponent<PlayerAttack>();
        playerProperty = GetComponent<PlayerProperty>();
    }
    public void UseItem (ItemSO itemSO)
    {
        switch (itemSO.itemType)
        {
            case ItemType.weapon:
                playerAttack.LoadWepon(itemSO);
                break;
            case ItemType.Consumabe:
                playerProperty.Usdrug(itemSO);
                break;
            default:
                break;
        }
    }
}
