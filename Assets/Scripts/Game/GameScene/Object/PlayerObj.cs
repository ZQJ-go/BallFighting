using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.TextCore.Text;

public class PlayerObj : BallBaseObj
{
    public Joystick joystick;
    
    
    public float baseSpeed; // 基础速度（未加速时）
    public float shrinkRate = 1f; // 每秒缩小比例
    public float minRadius = 5f; // 最小半径限制
    
    public bool isAccelerating = false;
    public bool isUsingTool = false;
    
    private Vector3 originalScale; // 初始缩放比例
    private float initialRadius;
    private SphereCollider sphereCollider;
    
    private MeshRenderer ballRenderer;
    private Color originalColor;
    public Color speedUpColor = Color.red;
    public bool isSpeedUp = false;
    
    public Color timeStopColor = Color.gray;
    public bool isTimeStop = false;
    
    public Color wuDiColor = Color.green;
    public bool isWuDi = false;
    
    public KeyCode fast = KeyCode.LeftShift;

    public int tools = 3;

    public int getTool = -1;

    public float toolTime = 5f;
    
    public bool afterUsed = false;
    
    public KeyCode useTool = KeyCode.E;
    // Start is called before the first frame update
    void Start()
    {
        // AddScore(100);
        transform.localScale = new Vector3(radius * 2, radius * 2, radius * 2);
        
        ballRenderer = GetComponent<MeshRenderer>();
        sphereCollider = GetComponent<SphereCollider>();
        speed = baseSpeed;
        originalScale = transform.localScale;
        initialRadius = radius;
        
        volume = Mathf.PI * 4 / 3 * Mathf.Pow(radius, 3);
        originalColor = ballRenderer.material.color;
    }

    // Update is called once per frame
    void Update()
    {
        //UsingTool();

        UpdateSizeFromRadius();

        bool isTouchOnUI = false;
        
        
        
        this.transform.Translate(Input.GetAxis("Vertical") * Vector3.forward * speed * Time.deltaTime);
        
        this.transform.Translate(Input.GetAxis("Horizontal") * Vector3.right * speed * Time.deltaTime);
        
        
         this.transform.Rotate(Input.GetAxis("Mouse X") * Vector3.up * anglespeed * Time.deltaTime);

         if (Input.GetKeyDown(KeyCode.E))
         {
             UsingTool();
         }

         if (Input.GetKey(KeyCode.LeftShift))
         {
             GamePanel.Instance.isSpeedButtonDown = true;
         }
         else
         {
             GamePanel.Instance.isSpeedButtonDown = false;
         }
        HandleAcceleration();

        Move();

        Character();
        //SyncSizeAndPhysics();
    }
    
    public void HandleAcceleration()
    {
        //isAccelerating = Input.GetKey(fast);
        
        if (GamePanel.Instance != null && radius > minRadius && GamePanel.Instance.isSpeedButtonDown)
        {
            // 加速状态：提升速度并缩小体积
            speed = baseSpeed * 3;
            ShrinkBall();
        }
        else
        {
            // 正常状态：恢复基础速度
            speed = baseSpeed;
        }
    }
    
    private void ShrinkBall()
    {
        if (radius > minRadius)
        {
            // 按比例缩小半径
            radius -= shrinkRate * Time.deltaTime;
            // 确保不会小于最小半径
            radius = Mathf.Max(radius, minRadius);
        }
    }
    
    private void SyncSizeAndPhysics()
    {
        // 计算缩放比例（基于初始半径）
        float scaleRatio = radius / (originalScale.x / 2); // 假设初始缩放对应半径
        transform.localScale = originalScale * scaleRatio;
        
        // 更新体积（球体体积公式） 
        volume = Mathf.PI * 4 / 3 * Mathf.Pow(radius, 3);
        
        // 如果有碰撞体，同步大小（假设使用SphereCollider）
        // SphereCollider collider = GetComponent<SphereCollider>();
        // if (collider != null)
        // {
        //     collider.radius = radius / scaleRatio; // 补偿缩放影响
        // }
    }
    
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

        Vector3 currentRot = transform.rotation.eulerAngles;
        
        currentRot.x = angle;
        
        currentRot.z = angle;
        
        transform.rotation = Quaternion.Euler(currentRot);
    }
    
    public override void Eat(BallBaseObj other)
    {
        base.Eat(other);
        // 确保吞噬后同步大小
        SyncSizeAndPhysics();
    }

    private void UpdateSizeFromRadius()
    {
        float scaleRatio = radius / initialRadius;
        transform.localScale = originalScale * scaleRatio;
        
        volume = Mathf.PI * 4 / 3 * Mathf.Pow(radius, 3);
        
        sphereCollider.center = Vector3.zero;
        
        // 2. 更新碰撞体大小（确保物理交互正确）
        // 碰撞体半径 = 初始碰撞体半径 * 缩放比例（抵消缩放对碰撞体的影响）
        //sphereCollider.radius = (radius / initialRadius) * scaleRatio * 0.5f;
    }

    public void AddScore(int score)
    {
        this.score += score;
    }
    
    private void OnTriggerEnter(Collider other)
    {
        // 检测碰撞对象是否是敌人球
        BallBaseObj enemy = other.GetComponent<BallBaseObj>();
        
        if (enemy != null)
        {
            // 核心判断：玩家球半径 > 敌人球半径 → 可以吃
            if (this.radius > enemy.radius)
            {
                // 1. 执行吞噬逻辑（体积、半径、分数增长）
                this.Eat(enemy);
                
                AddScore(enemy.score);
                
                // 2. 销毁被吃的敌人球
                Destroy(enemy.gameObject);
                // 3. 同步更新玩家球的大小（碰撞器、缩放）
                UpdateSizeFromRadius();
                // （可选）显示吞噬提示
                Debug.Log($"吃掉了敌人！当前分数：{score}");
            }
            else
            {
                // 玩家球更小 → 被敌人吃掉（比如游戏结束）
                Debug.Log("被敌人吃掉了！游戏结束");
                //Destroy(gameObject); // 销毁玩家
                // （可选）加载失败场景
            }
        }
    }

    public void UsingTool()
    {
        // isUsingTool = Input.GetKeyDown(useTool);
        if (tools > 0 && afterUsed == false)
        {
            afterUsed = true;
            tools--;
            getTool = Random.Range(0, 3);
             if (getTool == 0)
             {
                 SpeedUpVoice.Instance.Play();
             }
             else if (getTool == 1)
             {
                 TimeStopVoice.Instance.Play();
             }
             else if (getTool == 2)
             {
                 WudiVoice.Instance.Play();
             }
        }
    }

    public void Character()
    {
        if (afterUsed && getTool == 0)
        {
            //加速技能
            isSpeedUp = true;
            ballRenderer.material.color = speedUpColor;
            speed = speed * 2;
            toolTime -= Time.deltaTime;
            if (toolTime <= 0)
            {
                isSpeedUp = false;
                ballRenderer.material.color = originalColor;
                speed = baseSpeed;
                getTool = -1;
                afterUsed = false;
                toolTime = 5f;
            }
        }
         if (afterUsed && getTool == 1)
        {
            //时停技能
            isTimeStop = true;
            ballRenderer.material.color = timeStopColor;
            toolTime -= Time.deltaTime;
            if (toolTime <= 0)
            {
                isTimeStop = false;
                ballRenderer.material.color = originalColor;
                getTool = -1;
                afterUsed = false;
                toolTime = 5f;
            }
        }
        else if (afterUsed && getTool == 2)
        {
            //无敌技能
            isWuDi = true;
            ballRenderer.material.color = wuDiColor;
            toolTime -= Time.deltaTime;
            if (toolTime <= 0)
            {
                isWuDi = false;
                ballRenderer.material.color = originalColor;
                getTool = -1;
                afterUsed = false;
                toolTime = 5f;
            }
        }
    }
    
    
}
