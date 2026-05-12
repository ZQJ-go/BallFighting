using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    public GameObject enemyPrefab;
    
    public PlayerObj player;
    
    // 生成范围（x、z轴的最小/最大值，确保球在场景内）
    public float minSpawnX = -400f;
    public float maxSpawnX = 400f;
    public float minSpawnZ = -400f;
    public float maxSpawnZ = 400f;
    
    // 敌人属性的随机范围（大小、速度、分数）
    public float minRadius = 1f;
    public float maxRadius = 2f;
    public float minSpeed = 3f;
    public float maxSpeed = 6f;
    public int minScore = 2;
    public int maxScore = 20;
    
    // 生成控制（间隔、最大数量）
    public float spawnInterval = 2f; // 每2秒生成一个
    public int maxEnemyCount = 40;  // 最多同时存在30个敌人
    
    private List<GameObject> spawnedEnemies = new List<GameObject>();
    
    void Start()
    {
        // 初始生成一批敌人
        SpawnInitialEnemies(8); 
        // 启动循环生成协程
        StartCoroutine(SpawnEnemiesCoroutine());
    }
    
    // 初始生成指定数量的敌人
    void SpawnInitialEnemies(int count)
    {
        for (int i = 0; i < count; i++)
        {
            SpawnOneEnemy();
        }
    }
    
    // 协程：循环生成敌人，直到达到最大数量
    IEnumerator SpawnEnemiesCoroutine()
    {
        while (true)
        {
            yield return new WaitForSeconds(spawnInterval);
            if (spawnedEnemies.Count < maxEnemyCount)
            {
                SpawnOneEnemy();
            }
        }
    }
    
    void SpawnOneEnemy()
    {
        // 1. 随机生成位置（确保不在玩家附近）
        Vector3 randomPos;
        do
        {
            randomPos = new Vector3(
                Random.Range(minSpawnX, maxSpawnX),
                0, // y轴与玩家保持同一高度
                Random.Range(minSpawnZ, maxSpawnZ)
            );
        } while (Vector3.Distance(randomPos, player.transform.position) < 20f); // 避免生成在玩家旁边

        // 2. 随机生成敌人属性（大小、速度、分数）
        float randomRadius = Random.Range(minRadius, maxRadius);
        float randomSpeed = Random.Range(minSpeed, maxSpeed);
        int randomScore = Random.Range(minScore, maxScore);

        // 3. 实例化敌人预制体
        GameObject newEnemy = Instantiate(enemyPrefab, randomPos, Quaternion.identity);
        EnemyObj enemy = newEnemy.GetComponent<EnemyObj>();

        // 4. 给敌人赋值属性
        enemy.radius = randomRadius;
        enemy.speed = randomSpeed;
        enemy.score = randomScore;
        enemy.Player = player; // 赋值PlayerObj引用（用于大小判断）
        enemy.player = player.transform; // 赋值Transform引用（用于移动方向判断）
        enemy.UpdateSizeFromRadius(); // 同步视觉大小和碰撞器
        
        Vector3 currentPos = enemy.transform.position;
        
        currentPos.y = enemy.radius;
        
        enemy.transform.position = currentPos;
        
        enemy.RandomPos();

        // 5. 加入列表管理
        spawnedEnemies.Add(newEnemy);

        // // 6. 监听敌人销毁，及时从列表中移除
        // Destroy(newEnemy, 60f); // 可选：60秒后自动销毁，防止内存溢出
        // enemy.onDestroyed += () => spawnedEnemies.Remove(newEnemy);
    }
}
