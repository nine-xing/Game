using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CanerController : MonoBehaviour
{
    private float zoomSpeed = 5;
    private Vector3 offset;//3维向量
    private Transform playerTransform;
    void Start()
    {

        // playerTransform = GameObject.FindGameObjectsWithTag("Player").transform;“FindGameObjectsWithTag（）”是获取所有的括号内的标签，返回的是一个数组
        GameObject player = GameObject.FindWithTag("Player");
        playerTransform = player.transform;//获取transform（包含位置、旋转、缩放信息）组件
        offset = transform.position - playerTransform.position;//计算相机和玩家的偏移量
    }

    void Update()
    {
        
        transform.position = offset + playerTransform.position;//固定偏移量
        //print(Input.GetAxis("Mouse ScrollWheel"));
        float scroll = Input.GetAxis("Mouse ScrollWheel");//获取滚轮的轴，然后可以通过这个来修改放大缩小

        Camera.main.fieldOfView -= scroll * zoomSpeed;//让鼠标滚轮将画面向前放大，向后缩小

        Camera.main.fieldOfView =  Mathf.Clamp(Camera.main.fieldOfView,20,50);//"Mathf.Clamp()"限制一个数值的最小和最大值


    }
}
