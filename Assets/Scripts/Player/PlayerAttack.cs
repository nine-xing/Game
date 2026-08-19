using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerAttack : MonoBehaviour
{
    public Weapon Weapon;//定义一个父类用于获取不同武器攻击
    public Sprite WeaponIcon;
    void Start()
    {
        
    }

    
    void Update()
    {
        if (Weapon != null && Input.GetKeyDown(KeyCode.Space))
        {
            Weapon.Attack();
        }
    }
    public void LoadWeapon(Weapon weapon)
    {
        this.Weapon = weapon;
    }

    public void LoadWepon(ItemSO itemSO)//加载武器
    {
        if(Weapon != null) 
            {
            Destroy(Weapon.gameObject);
            Weapon = null;
            }

        string prefabName = itemSO.prefab.name;
        Transform weaponParent = transform.Find(prefabName + "Position");
        GameObject weaponGo = GameObject.Instantiate(itemSO.prefab);
        weaponGo.transform.parent = weaponParent;
        weaponGo.transform.localPosition = Vector3.zero;
        weaponGo.transform.localRotation = Quaternion.identity;

        this.Weapon = weaponGo.GetComponent<Weapon>();
        this.WeaponIcon = itemSO.icon;
        PlayerPropertyUI.Instance.UpdatePlayerPropertyUI();//传入武器信息给ui，用于更新角色属性
    }

    public void UnloadWapon()
    {
        Weapon = null;
    }

    /*public void UnLoadEeapon()//卸载武器
    {
        Weapon = null;
    }
*/
}
