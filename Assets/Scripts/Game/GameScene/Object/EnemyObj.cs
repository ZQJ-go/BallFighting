using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyObj : BallBaseObj
{
    public PlayerObj Player;
    public Transform player; // 玩家目标（在Inspector中拖入Player对象）
    public float chaseRange = 50f; // 追逐范围
    
    private SphereCollider sphereCollider;

    public Vector3 randomPosition;
    
    public float minX = -20f;

    public float maxX = 20f;
    
    public float minZ = -20f;
    public float maxZ = 20f;

    private bool isCatch = false;
    
    private int moveStyle = 0;
    
    private bool isWaiting = false;

    private float time = 3f;

    private Vector3 originalPos;

    
    void Start()
    {
        sphereCollider = GetComponent<SphereCollider>();
        // 初始化敌人的半径、体积（示例值，可根据需求调整）
        radius = Random.Range(1.2f, 3.5f); // 随机初始大小（确保有大有小）
        volume = Mathf.PI * 4 / 3 * Mathf.Pow(radius, 3);
        score = Random.Range(5, 25); // 随机分数
        speed = Random.Range(10f, 20f); // 随机移动速度
        // 初始化大小
        UpdateSizeFromRadius();
    }

    void Update()
    {
        sphereCollider.radius = 0.5f;
        if (randomPosition.y != radius)
        {
            randomPosition.y = radius;
        }

        if (!Player.isTimeStop)
        {
            Move(); // 每帧执行移动
        }
        else
        {
            originalPos = transform.position;
            TimeStop();
        }
    }

    // 敌人移动逻辑：向玩家移动（在追逐范围内）
    public override void Move()
    {
        Vector3 currentPos = transform.position;
        
        currentPos.y = radius;

        if (currentPos.x + radius > 490)
        {
            currentPos.x = 490 - radius;
        }

        if (currentPos.x - radius < -490)
        {
            currentPos.x = -490 + radius;
        }

        if (currentPos.z + radius > 490)
        {
            currentPos.z = 490 - radius;
        }

        if (currentPos.z - radius < -490)
        {
            currentPos.z = -490 + radius;
        }
        
        transform.position = currentPos;
        
        Vector3 direction = (player.position - transform.position).normalized;

        float distance = Vector3.Distance(transform.position, player.position);

        if (moveStyle == 0)
        {
            if (distance <= chaseRange)
            {
                isCatch = true;
            
                if (radius > Player.radius)
                {
                    Catch(direction);
                }
                else
                {
                    Escape(direction);
                }
            }
            else
            {
                if (isCatch == true)
                {
                    RandomPos();
                    isCatch = false;
                }
            
                Runing();
            }
        }
        
        
        if (moveStyle == 1)
        {
            if(distance > chaseRange)
                Wait();
            else
            {
                isWaiting = false;
                time = 3f;
                moveStyle = 0;
                isCatch = true;
                if (radius > Player.radius)
                {
                    Catch(direction);
                }
                else
                {
                    Escape(direction);
                }
            }
        }
        
    }

    // 敌人的碰撞检测：判断是否能吃玩家
    private void OnTriggerEnter(Collider other)
    {
        PlayerObj player = other.GetComponent<PlayerObj>();
        if (player != null)
        {
            // 敌人半径 > 玩家半径 → 吃玩家
            if (this.radius > player.radius && Player.isWuDi == false)
            {
                this.Eat(player);
                //player.gameObject.SetActive(false);
                UpdateSizeFromRadius(); // 更新敌人大小
                Debug.Log("敌人吃掉了玩家！");
                
                GameOverVoice.Instance.Play();
                
                // 1. 显示鼠标图标
                Cursor.visible = true;
                // 2. 解锁鼠标，允许自由移动
                Cursor.lockState = CursorLockMode.None;
                
                GameOver gameOverPanel = GameOver.Instance; // 假设Basepanel有Instance单例
                gameOverPanel.UpdateScoreAndVolume(); // 更新最新分数
                gameOverPanel.ShowMe(); // 显示面板
                Time.timeScale = 0; // 暂停游戏
            }
        }
    }

    // 同步敌人的大小（缩放和碰撞器）
    public void UpdateSizeFromRadius()
    {
        // 缩放：半径*2（确保视觉大小与半径匹配）
        transform.localScale = new Vector3(radius * 2, radius * 2, radius * 2);
        // 同步碰撞器大小
        SphereCollider collider = GetComponent<SphereCollider>();
        if (collider != null)
        {
            collider.radius = 0.4f; // 碰撞器半径与球半径一致
        }
    }
    
    private void Catch(Vector3 direction)
    {
        transform.Translate(direction * speed * Time.deltaTime);
    }

    private void Escape(Vector3 direction)
    {
        transform.Translate(-1 * direction * speed * Time.deltaTime);
    }
    
    public void RandomPos()
    {
        float randomX = transform.position.x + Random.Range(minX, maxX);
        float randomZ = transform.position.z + Random.Range(minZ, maxZ);
        randomPosition = new Vector3(randomX, radius, randomZ);
    }

    private void Runing()
    {
        Vector3 distance = randomPosition - transform.position;
        

        this.transform.Translate(distance.normalized * speed * Time.deltaTime);

        if (Vector3.Distance(transform.position, randomPosition) < 0.1f)
        {
            originalPos = transform.position;
            moveStyle = Random.Range(0, 2);
            //moveStyle = 1;
            if (moveStyle == 0)
            {
                RandomPos();
            }

        }
    }
    
    private void Wait()
    {
        isWaiting = true; // 标记为正在等待
        transform.position = originalPos;
        time -= Time.deltaTime;

        if (time < 0)
        {
            time = 3f;
            // 等待结束：切换回移动状态，生成新目标位置
            moveStyle = 0; // 切回移动模式
            RandomPos(); // 生成新的随机移动目标
            isWaiting = false; // 取消等待标记
        }
        
    }

    private void TimeStop()
    {
        transform.position = originalPos;
    }
    
    public event System.Action onDestroyed; // 销毁事件

}
