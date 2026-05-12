using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TexiaoObj : MonoBehaviour
{
    public GameObject FastTexiaoObj;
    
    public GameObject WudiTexiaoObj;
    
    public PlayerObj player;

    private GameObject texiao;

    void Update()
    {
        if (player != null)
        {
            
            
            if (GamePanel.Instance != null && GamePanel.Instance.isSpeedButtonDown && player.radius > player.minRadius)
            {
                texiao = Instantiate(FastTexiaoObj, player.transform.position, player.transform.rotation, player.transform);
                // 获取实例化特效的粒子系统
                ParticleSystem ps = texiao.GetComponent<ParticleSystem>();
                
                if (ps != null)
                {
                    //同步特效大小与玩家半径
                    var main = ps.main;
                    main.startSize = player.radius; // 粒子大小设为玩家半径
                    
                    // texiao.transform.localScale = new Vector3(
                    //     player.radius / 4, 
                    //     player.radius / 4, 
                    //     player.radius / 4
                    // );
                }
                
                
                Destroy(texiao, 0.5f); // 假设特效持续1秒
            }

            if (player.getTool == 2 && player.afterUsed)
            {
                texiao = Instantiate(WudiTexiaoObj, player.transform.position, Quaternion.Euler(-90, 0, 0), player.transform);
                // 获取实例化特效的粒子系统
                ParticleSystem ps = texiao.GetComponent<ParticleSystem>();
                
                if (ps != null)
                {
                    //同步特效大小与玩家半径
                    var main = ps.main;
                    main.startSize = player.radius; // 粒子大小设为玩家半径
                }
                
                Destroy(texiao, 0.5f); // 假设特效持续1秒
            }
        }
    }
    
}
