using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GamePanel : Basepanel<GamePanel>
{
    public static GamePanel Instance;
    
    public bool isSpeedButtonDown = false;
    
    public PlayerObj player;
    
    public CustomGUILabel labScore;
    public CustomGUILabel labTime;
    public CustomGUIButton btnSettings;
    public CustomGUIRepeatButton btnSpeed;
    public CustomGUIButton btnTool;
    public CustomGUILabel labTool;
    
    public int nowScore;
    
    public KeyCode Setting = KeyCode.Escape;
    
    public bool isSetting = false;
    
    public float nowTime = 120;

    private int time;

    public int nowTool;
    
    private bool hasPlayedVictorySound = false; // 新增：播放标记
    
    void Awake()
    {
        Instance = this;
        nowScore = player.score;
    }
    // Start is called before the first frame update
    void Start()
    {
        
        btnSettings.clickEvent += () =>
        {
            print("123");
            SettingPanel.Instance.ShowMe();
            
            Time.timeScale = 0;
        };

        btnTool.clickEvent += () =>
        {
            player.UsingTool();
            print("123");
        };

        // btnSpeed.clickEvent += () =>
        // {
        //     player.HandleAcceleration();
        // };
        btnSpeed.clickEvent += () => isSpeedButtonDown = true;
        // 若按钮是“按住式”，还需绑定抬起事件重置状态
        btnSpeed.onPointerUpEvent += () => isSpeedButtonDown = false; 
    }

    // Update is called once per frame
    void Update()
    {
        isSetting = Input.GetKey(Setting);
        if (isSetting)
        {
            // 1. 显示鼠标图标
            Cursor.visible = true;
            // 2. 解锁鼠标，允许自由移动
            Cursor.lockState = CursorLockMode.None;
            
            SettingPanel.Instance.ShowMe();
            
            Time.timeScale = 0;
        }
        
        if (nowTime <= 0)
        {
            if (!hasPlayedVictorySound)
            {
                VictoryVoice.Instance.Play();
                hasPlayedVictorySound = true;
            }
            // 1. 显示鼠标图标
            Cursor.visible = true;
            // 2. 解锁鼠标，允许自由移动
            Cursor.lockState = CursorLockMode.None;
            
            gameOver();
        }
        nowTool = player.tools;
        
        nowScore = (int)player.score;

        if (player.isTimeStop == false)
        {
            nowTime -= Time.deltaTime;
        
            time = (int)nowTime;
        }
        
        
        labTime.content.text = time.ToString();
        
        labScore.content.text = nowScore.ToString();
        
        labTool.content.text = nowTool.ToString();
    }

    

    public void AddSpeed()
    {
        player.speed *= 2;
    }

    public void gameOver()
    {
        
        GameOver gameOverPanel = GameOver.Instance; // 假设Basepanel有Instance单例
        gameOverPanel.UpdateScoreAndVolume(); // 更新最新分数
        gameOverPanel.ShowMe(); // 显示面板
        Time.timeScale = 0; // 暂停游戏
    }
}
