using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    [Tooltip("要跟随的球体")]
    public Transform target;
    
    [Tooltip("摄像机与球体的相对距离")]
    public Vector3 offset = new Vector3(0, 2, -5); // 上方和后方的距离
    
    [Tooltip("摄像机转向的平滑度")]
    public float rotateSmoothness = 10f;
    
    [Tooltip("摄像机位置的平滑度")]
    public float positionSmoothness = 5f;
    
    [Tooltip("俯视角度（ degrees）")]
    public float downAngle = 30f; // 新增：俯视角度，默认30度

    private Vector3 targetPosition;
    private Quaternion targetRotation;
    
    
    
    void LateUpdate()
    {
        if (target == null) return;

        // 1. 计算摄像机目标位置（基于球体位置和偏移量）
        // 偏移量会随球体旋转而同步转向，确保始终在球体"后方"
        targetPosition = target.TransformPoint(offset);
        
        // 2. 平滑移动到目标位置
        transform.position = Vector3.Lerp(transform.position, targetPosition, 
            positionSmoothness * Time.deltaTime);
        
        // Vector3 lookDirection = target.position - transform.position;

        
        
        // 3. 让摄像机看向球体的移动方向（而非球体本身）
        // 获取球体的移动方向（前方向）
        Vector3 lookDirection = target.forward;
        // 确保Y轴方向水平（避免仰视/俯视时的倾斜）
        lookDirection.y = 0;
        lookDirection.Normalize();
        
        
        
        
        // 如果有移动方向（非静止），则转向移动方向
        if (lookDirection.magnitude > 0.1f)
        {
            targetRotation = Quaternion.LookRotation(lookDirection);
            
            targetRotation *= Quaternion.Euler(downAngle, 0, 0);
            
            // 平滑旋转
            transform.rotation = Quaternion.Lerp(transform.rotation, targetRotation, 
                rotateSmoothness * Time.deltaTime);
            
        }
    }
}
