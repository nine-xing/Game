using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ScytheWeapon : Weapon
{
    public const string ANIM_PARM_ISATTACK = "isAttack";//const 常量  这里表示定义一个ANIM_PARM_ISATTACK常量方便调用
    public Animator anim;
    public int atkValue = 50;

    public void Start()
    {
        anim = GetComponent<Animator>();
    }
    public override void Attack()//override：覆盖/重写
    {
        /*  base.Attack();//base:父类
          //ase.Attack():在执行我自己的方法之前，先执行一遍父类的方法*/
        anim.SetTrigger(ANIM_PARM_ISATTACK);//SetTrigger：触发器
    }

    public void OnTriggerEnter(Collider other)//Collider other碰撞体组件 other撞上来的另一个物体的碰撞器
    {
        if (other.tag == "Enemy")
        {
            other.GetComponent<Enemy>().TakeDamage(atkValue);
        }
        

    }


}
