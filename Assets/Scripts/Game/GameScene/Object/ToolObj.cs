using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ToolObj : MonoBehaviour
{
    public PlayerObj player;
    
    public float rotationSpeed = 20;

    private SphereCollider sphereCollider;
    
    public event System.Action onDestroyed;

    void Awake()
    {
        sphereCollider = GetComponent<SphereCollider>();
    }
    
    // Update is called once per frame
    void Update()
    {
        
        
        this.transform.Rotate(Vector3.up, rotationSpeed * Time.deltaTime);
        
    }
    
    private void OnTriggerEnter(Collider other)
    {
        PlayerObj player = other.GetComponent<PlayerObj>();
        if (player != null)
        {
            player.tools++;
            Destroy(this.gameObject);
            Debug.Log("获得了道具！");
        }
    }
    private void OnDestroy()
    {
        onDestroyed?.Invoke(); // 通知Spawner移除列表中的引用
    }
}
