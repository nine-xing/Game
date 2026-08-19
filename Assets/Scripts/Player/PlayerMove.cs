using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.EventSystems;

public class NewBehaviourScript : MonoBehaviour
{

    private NavMeshAgent playerAgent;//NavMeshAgent在网格上的自动寻路和移动
    void Start()
    {
        playerAgent = GetComponent<NavMeshAgent>();//查找玩家身上是否有NavMeshAgent组件
    }

    void Update()
    {
        if (Input.GetMouseButtonDown(0) && EventSystem.current.IsPointerOverGameObject() == false)//获取鼠标点击事件 确保点击ui不会移动
        {//IsPointerOverGameObject()：这是 EventSystem 的一个方法。它的字面意思是“指针是否在游戏物体上”这里是UI
            Ray ray =  Camera.main.ScreenPointToRay(Input.mousePosition);//先获取名Camera的摄像机，然后由相机向发射点发射一条射线到鼠标点击处 ray包含了起点和方向2个变量
           
            RaycastHit hit;//用于存储射线与物体碰撞后的信息
            bool isCollide = Physics.Raycast(ray,out hit);//检测ray射线是否击中碰撞物并存入hit 
            //out 是 C# 的一个关键字，意思是“把结果输出到这个变量里”
            if (isCollide) {

                if (hit.collider.tag == "Ground")
                {
                    playerAgent.stoppingDistance = 0;//stoppingDistance:停止距离
                    playerAgent.SetDestination(hit.point);//"hit.point"碰撞点的世界坐标 "SetDestination()"会使玩家移动到后面的坐标处


                }else if( hit.collider.tag == "Interactable")
                {
                    hit.collider.GetComponent<InteractableObject>().OnClick(playerAgent);//获取InteractableObject类上的一个OnClick()方法



                }
               

            }
        }
    }

}
