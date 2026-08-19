using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu()]//让我们可以通过右键创建一个储存数据的文件
public class ItemSO : ScriptableObject
{
    public string name;
    public ItemType itemType; //物品类型
    public string description; //物品介绍
    public List<Property> propertyList; //定义一个集合用于储存各种可变的数值 
    public Sprite icon;
    public GameObject prefab;  /// 物品对应的3D模型/预制体
}
public enum ItemType//类型 enum枚举(用于限制所选类型)
{
    weapon,
    Consumabe
}

[Serializable]//序列化  为了让u3d将这个类解开，把里面的属性显示到面板上
public class Property //属性
{
    public PropertyType propertyType;
    public int value;
    //将属性名和数值打包进一个类里，方便自由更改
    public Property()
    {

    }
    public Property(PropertyType propertyType, int value)
    {
        this.propertyType = propertyType;
        this.value = value;
    }
}

public enum PropertyType //同上
{
    HpValue,
    EnergyValue,//能量值
    MentalValue,//精神
    SpeedValue,//速度
    AttacckValue//攻击力
}
