using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEditor;
using UnityEngine;

public class JavalinBullent : MonoBehaviour
{
    public int atkValue = 30;
    public Rigidbody rgb;
    public Collider col;

    public void Start()
    {
        rgb = GetComponent<Rigidbody>();
        col = GetComponent<Collider>();
        
        
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.collider.tag == ("player")) { return; } ;//防止标枪会因为触碰到玩家而发生异常

        
        rgb.isKinematic = true;//是否为运动学，是受物理引擎控制就会停下来   
        col.enabled = false;//关闭碰撞

        transform.parent = collision.gameObject.transform;

        Destroy(this.gameObject, 4f);//1s后删除游戏对象

        if (collision.gameObject.tag == Tag.ENEMY)
        {
            collision.gameObject.GetComponent<Enemy>().TakeDamage(atkValue);//伤害     
        }
    }
}
