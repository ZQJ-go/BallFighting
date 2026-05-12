using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

[ExecuteAlways]
public class Map : MonoBehaviour
{
    [Tooltip("要跟踪的小球")]
    public Transform targetBall;

    public PlayerObj player;
    
    [Tooltip("摄像机在小球正上方的高度")]
    public float heightAboveBall = 20f; // 可根据场景大小调整
    
    [Tooltip("摄像机的俯视角度（固定90度为正俯视）")]
    public float cameraAngle = 90f;
    
    [Tooltip("小地图是否随小球旋转（false为固定方向）")]
    public bool rotateWithBall = false;

    private Camera minimapCamera;

    void Start()
    {
        // 获取小地图摄像机组件
        minimapCamera = GetComponent<Camera>();
        
        // 初始化小地图摄像机角度（正俯视）
        transform.rotation = Quaternion.Euler(cameraAngle, 0, 0);
    }

    void LateUpdate()
    {
        if (targetBall == null) return;

        heightAboveBall = player.radius * 20;
        
        if(heightAboveBall > 900) heightAboveBall = 900;
        
        // 1. 保持在小球正上方（X、Z与小球一致，Y为固定高度）
        Vector3 newPosition = new Vector3(
            targetBall.position.x, 
            targetBall.position.y + heightAboveBall, 
            targetBall.position.z
        );
        transform.position = newPosition;

        // 2. 可选：是否随小球旋转（让小地图方向与小球朝向同步）
        if (rotateWithBall)
        {
            // 只保留Y轴旋转（水平方向）
            Quaternion targetRotation = Quaternion.Euler(
                cameraAngle, 
                targetBall.eulerAngles.y, 
                0
            );
            transform.rotation = targetRotation;
        }
    }
}
