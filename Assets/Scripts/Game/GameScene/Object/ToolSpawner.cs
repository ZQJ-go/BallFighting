using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ToolSpawner : MonoBehaviour
{
    // 道具预制体（需在Inspector中拖入ToolObj的预制体）
    public GameObject toolPrefab;
    // 玩家对象（用于判断生成位置是否在玩家附近）
    public PlayerObj player;
    
    // 生成范围（x、z轴的最小/最大值，根据你的场景调整）
    public float minSpawnX = -400f;
    public float maxSpawnX = 400f;
    public float minSpawnZ = -400f;
    public float maxSpawnZ = 400f;
    
    // 生成控制参数
    public float spawnInterval = 10f; // 每10秒生成一个道具
    public int maxToolCount = 5; // 场景中最多同时存在5个道具
    
    // 已生成的道具列表（用于数量管理）
    private List<GameObject> spawnedTools = new List<GameObject>();

    void Start()
    {
        // 初始生成一批道具
        SpawnInitialTools(2);
        // 启动循环生成协程
        StartCoroutine(SpawnToolsCoroutine());
    }

    // 初始生成指定数量的道具
    void SpawnInitialTools(int count)
    {
        for (int i = 0; i < count; i++)
        {
            SpawnOneTool();
        }
    }

    // 协程：循环生成道具，直到达到最大数量
    IEnumerator SpawnToolsCoroutine()
    {
        while (true)
        {
            yield return new WaitForSeconds(spawnInterval);
            // 若当前道具数量小于最大值，则生成新道具
            if (spawnedTools.Count < maxToolCount)
            {
                SpawnOneTool();
            }
        }
    }

    // 生成单个道具的核心逻辑
    void SpawnOneTool()
    {
        // 1. 随机生成位置（确保不在玩家附近，避免刚生成就被拾取）
        Vector3 randomPos;
        do
        {
            randomPos = new Vector3(
                Random.Range(minSpawnX, maxSpawnX),
                6f, // 道具的y轴高度（根据你的模型调整，避免陷入地面）
                Random.Range(minSpawnZ, maxSpawnZ)
            );
        } while (Vector3.Distance(randomPos, player.transform.position) < 15f); // 与玩家保持15米以上距离

        // 2. 实例化道具预制体
        GameObject newTool = Instantiate(toolPrefab, randomPos, Quaternion.identity);
        // 3. 给道具的ToolObj组件赋值玩家引用（如果ToolObj需要的话）
        ToolObj tool = newTool.GetComponent<ToolObj>();
        if (tool != null)
        {
            tool.player = player; // 关联玩家（确保ToolObj的OnTrigger能正确识别玩家）
        }

        // 4. 加入列表管理
        spawnedTools.Add(newTool);

        // 5. 监听道具销毁（被玩家拾取或超时），从列表中移除
        // 超时自动销毁（避免长期未被拾取导致场景堆积）
        Destroy(newTool, 60f); 
        // 当道具被销毁时，从列表中移除
        newTool.GetComponent<ToolObj>().onDestroyed += () => spawnedTools.Remove(newTool);
    }
}