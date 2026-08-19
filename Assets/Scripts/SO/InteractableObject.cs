using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

public class InteractableObject : MonoBehaviour
{
    private NavMeshAgent playerAgent;
    private bool haveInteracted = false;//为了防止一直做交互的行为
    public void OnClick(NavMeshAgent PlayerAgent)//OnClick()是一个可交互的方法
    {
        this.playerAgent = PlayerAgent;//把传进来的玩家存到刚刚定义的私有变量里
        PlayerAgent.stoppingDistance = 2;//stoppingDistance：制动距离
        PlayerAgent.SetDestination(transform.position);//SetDestination（）：设置目的地（一个3维坐标轴）
        haveInteracted = false;//可以使玩家重复触发交互行为，在每次互动时只执行一次
        //haveInteracted：互动
        // Interact();
    }
    public void Update()
    {
        if(playerAgent!= null && haveInteracted == false && playerAgent.pathPending == false)
        {
            if(playerAgent.remainingDistance <= 2 )//距离小于等于2
            {
                Interact();
                haveInteracted=true;// haveInteracted：已互动
            }
            
        }

    }


    protected virtual void Interact()
     //protected（受保护的）：意思是这个方法只能在自己这个脚本，或者继承它的子类脚本里使用，外部的代码不能随便乱调。
    {
        print("hello,worlld");
}
}
