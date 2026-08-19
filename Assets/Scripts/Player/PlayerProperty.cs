using System;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class PlayerProperty : MonoBehaviour
{
    public Dictionary<PropertyType, List<Property>> propertyDict;//通过字典添加属性，方便后续添加其他东西（装备属性的加成）

    public int hpValue=100;
    public int maxHpValue=100;
    public int energyValue=100;//饥饿
    public int mentalValue = 100;//精神

    public int level = 1;//初始等级
    public int currentExe = 0;
    void Awake()
    {
        propertyDict = new Dictionary<PropertyType, List<Property>>();//初始化
        
        propertyDict.Add(PropertyType.SpeedValue, new List<Property>());//速度
        propertyDict.Add(PropertyType.AttacckValue, new List<Property>());//攻击

        AddProperty(PropertyType.SpeedValue, 5);
        AddProperty(PropertyType.AttacckValue, 20);

        EventCenter.OnEnemyDied += OnEnemyDied;
;
    }

    public void Usdrug(ItemSO itemSO)
    {
        foreach(Property p in itemSO.propertyList)
        {
            AddProperty(p.propertyType, p.value);
        }
        PlayerPropertyUI.Instance.UpdatePlayerPropertyUI();
    }
    public void AddProperty(PropertyType pt,int value)
    {
        
        switch (pt)
        {
            case PropertyType.HpValue:
                //hpValue += value;
                if(hpValue >= maxHpValue)
                {
                    maxHpValue += value;
                }
                else
                {
                    hpValue += value;
                }
                return;
            case PropertyType.EnergyValue:
                energyValue += value;
                return;
            case PropertyType.MentalValue:
                mentalValue += value;
                return;
          
        }
        
        List<Property> list;
        propertyDict.TryGetValue(pt, out list);//获取
        list.Add(new Property(pt,value));//添加属性值
    }

    public void RemoveProperty(PropertyType pt,int value)
    {
        switch (pt)
        {
            case PropertyType.HpValue:
                hpValue -= value;
                return;
            case PropertyType.EnergyValue:
                energyValue -= value;
                return;
            case PropertyType.MentalValue:
                mentalValue -= value;
                return;

        }

        List<Property> list;
        propertyDict.TryGetValue(pt, out list);//获取

        list.Remove(list.Find(x => x.value == value));
    }
    private void OnDestroy()
    {
        EventCenter.OnEnemyDied -= OnEnemyDied;
    }
    private void OnEnemyDied(Enemy enemy)
    {
        this.currentExe += enemy.exp;
        if (currentExe >= level *30 )
        {
            currentExe -= level * 30;
            level++;
            PlayerPropertyUI.Instance.UpdatePlayerPropertyUI();
        }
    }

}
