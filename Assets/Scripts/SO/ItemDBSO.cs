using System.Collections;
using System.Collections.Generic;
using Unity.Properties;
using UnityEngine;

[CreateAssetMenu()]
public class ItemDBSO : ScriptableObject
{//用来储存ItemSO创建的游戏文件
    public List<ItemSO> itemlist;
}
