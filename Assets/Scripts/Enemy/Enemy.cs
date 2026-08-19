using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEditor.VersionControl;
using UnityEngine;
using UnityEngine.AI;

public class Enemy : MonoBehaviour
{

    public enum EnemyState
    {
        NormalState,// 正常状态
        FightingState,// 战斗状态
        MovingState,
        RestingState //休息状态
    }

    private EnemyState state = EnemyState.NormalState;
    private EnemyState ChildState = EnemyState.RestingState;

    private NavMeshAgent enemyAgent;
    public float restTime = 2;//休息时间
    private float restTimer = 0;//计时器

    public int HP;

    public int exp = 20;
    void Start()
    {
        enemyAgent = GetComponent<NavMeshAgent>();
        StartCoroutine(NormalState());
    }
     void Update()
    {
       /* if (state == EnemyState.NormalState)
        {         
            if (ChildState == EnemyState.RestingState)
            {          
                restTimer += Time.deltaTime;
                if (restTimer > restTime)
                {
                Vector3 randomposition = FindRandomPosition();//随机
                enemyAgent.SetDestination(randomposition);//SetDestination设置目的地
                    ChildState = EnemyState.MovingState;
                }
            }
            else if (ChildState == EnemyState.MovingState)
            {
                if(enemyAgent.remainingDistance <= 0)
                {
                restTimer = 0;
                ChildState = EnemyState.RestingState;
                }
                
            }
        }*/
      

    }
    //两种方法皆可
    IEnumerator NormalState()
     {
         while (state == EnemyState.NormalState)
         {
             Vector3 randomposition = FindRandomPosition();//随机
             enemyAgent.SetDestination(randomposition);
             ChildState = EnemyState.MovingState;
             while(enemyAgent.remainingDistance <=0)
             {//pathPending计算路径距离  remainingDistance剩余距离
                 yield return null;
             }
            yield return new WaitForSeconds(2);//WaitForSeconds()  等待秒数
        }
     }
    Vector3 FindRandomPosition ()
    {
        Vector3 randomDir = new Vector3(Random.Range(-1f, 1f), 0, Random.Range(-1f, 1f));//随机方向
        return transform.position + randomDir.normalized * Random.Range(2, 5);
        //.normalize  将这个向量的长度强制变成 1，但方向保持不变
    }
    public void TakeDamage(int damge)//怪物受伤
    {
        HP -= damge;
        if (HP <= 0)
        {
            Die();
        }
    }

    private void Die()
    {
        GetComponent<Collider>().enabled = false;
        int count = 4;
            for (int i = 0; i < count; i++)
            {
                SpawnPickableItem();
            }
        EventCenter.EnemyDied(this);//死亡事件
            Destroy(this.gameObject);
    }
    private void SpawnPickableItem()
    {
        ItemSO item = ItemDBManger.Instance.GetRandomItem();
        GameObject go = GameObject.Instantiate(item.prefab, transform.position, Quaternion.identity);
        go.tag = Tag.INTERACTABLE;
        //Animation anim = go.GetComponent<Animation>();
        Animator anim = go.GetComponent<Animator>();

        if (anim != null)
        {

            anim.enabled = false;
        }
        pickableObjeckct po = go.AddComponent<pickableObjeckct>();
        po.itemSO = item;

        Collider collider = go.AddComponent<Collider>();
        if (collider != null)
        {
            collider.enabled = false;
            collider.isTrigger = false;
        }
        Rigidbody rgd = go.GetComponent <Rigidbody>();
        if (rgd != null)
        {
            rgd.isKinematic = false;
        }
    }
}
