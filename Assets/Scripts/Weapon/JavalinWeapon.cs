using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class JavalinWeapon : Weapon
{
    public float bulletSpeed;
    public GameObject bulletPrefad;
    public GameObject bulletGo;

    public void Start()
    {
        SpawnBullent();
    }

    public override void Attack()
    {

        if (bulletGo != null)
        {
            bulletGo.transform.parent = null;
            bulletGo.GetComponent<Rigidbody>().velocity = transform.forward * bulletSpeed;//方向*快慢 
            Destroy(bulletGo, 10);
            bulletGo.GetComponent<Collider>().enabled = true;
            bulletGo = null;
            Invoke("SpawnBullent", 0.5f);//Invoke延时调用的函数 
        }
        else
        {
            return;
        }
    }

    public void SpawnBullent()
    {
        bulletGo = GameObject.Instantiate(bulletPrefad, transform.position, transform.rotation);//子弹
        bulletGo.transform.parent = transform;//让子弹的父级变成自己  parent：父
        bulletGo.GetComponent<Collider>().enabled = false;

        Transform child = bulletGo.transform;
        if (tag == Tag.INTERACTABLE)
        {
            // 2. 获取子物体身上的 Rigidbody
            Rigidbody rb = child.GetComponent<Rigidbody>();
            // 3. 解除 Y 轴冻结（位运算）
            rb.constraints &= ~RigidbodyConstraints.FreezePositionY;
            bulletGo.GetComponent<Collider>().enabled = true;
            Destroy(bulletGo.GetComponent<JavalinBullent>());
            bulletGo.tag = Tag.INTERACTABLE;
            pickableObjeckct po = bulletGo.AddComponent<pickableObjeckct>();
            po.itemSO = GetComponent<pickableObjeckct>().itemSO;
            bulletGo.transform.parent = null;//父级为空
            Destroy(this.gameObject);

        }
    }
}

