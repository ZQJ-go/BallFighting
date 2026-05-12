using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameOver : Basepanel<GameOver>
{
    public PlayerObj player;
    
    private int score;
    
    private int volume;
    
    public CustomGUILabel labScore;
    
    public CustomGUILabel labVolume;
    
    public CustomGUIButton btnQuit;
    
    public CustomGUIInput input;
    
    // Start is called before the first frame update
    void Start()
    {
        btnQuit.clickEvent += () =>
        {
            GameDataMgr.Instance.AddRankInfo(input.content.ToString(), score, volume);
            Time.timeScale = 1;
            SceneManager.LoadScene("BeginScene");
        };
        HideMe();
    }



    public void setScore()
    {
        this.score = (int)player.score;
    }

    public void setVolume()
    {
        this.volume = (int)player.volume;
    }
    
    public void UpdateScoreAndVolume()
    {
        if (player == null)
        {
            Debug.LogError("GameOver面板的player未赋值！");
            return;
        }
        // 获取玩家最终的分数和体积
        score = (int)player.score;
        volume = (int)player.volume;
        // 更新UI显示
        labScore.content.text = score.ToString();
        labVolume.content.text = volume.ToString("F0");
    }
}
