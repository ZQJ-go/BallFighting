using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class SettingPanel : Basepanel<SettingPanel>
{
    
    public CustomGUISlider sliderMusic;
    public CustomGUISlider sliderVoice;
    
    public CustomGUIToggle toggleMusic;
    public CustomGUIToggle toggleVoice;
    
    public CustomGUIButton btnClose;
    
    public CustomGUIButton btnQuit;
    
    // Start is called before the first frame update
    void Start()
    {
        sliderMusic.changeValue += (value) =>
        {
            GameDataMgr.Instance.ChangeMusic(value);
        };

        sliderVoice.changeValue += (value) =>
        {
            GameDataMgr.Instance.ChangeVoice(value);
        };

        toggleMusic.changeValue += (value) =>
        {
            GameDataMgr.Instance.OpenOrCloseMusic(value);
        };

        toggleVoice.changeValue += (value) =>
        {
            GameDataMgr.Instance.OpenOrCloseVoice(value);
        };

        btnClose.clickEvent += () =>
        {
            HideMe();
            
            if(SceneManager.GetActiveScene().name == "BeginScene")
            BeginPanel.Instance.ShowMe();

            if (SceneManager.GetActiveScene().name == "GameScene")
            {
                // 1. 隐藏鼠标图标
                Cursor.visible = false;
                // 2. 锁定鼠标到屏幕中心（防止鼠标移动出游戏窗口）
                Cursor.lockState = CursorLockMode.Locked;
            }
            
        };
        
        if(SceneManager.GetActiveScene().name == "GameScene")
        btnQuit.clickEvent += () =>
        {
            QuitPanel.Instance.ShowMe();
            
            HideMe();
            
            Time.timeScale = 0;
        };
        
        HideMe();
    }

    public void UpdatePanelInfo()
    {
        MusicData data = GameDataMgr.Instance.musicData;

        sliderMusic.nowValue = data.MusicValue;
        sliderVoice.nowValue = data.VoiceValue;
        toggleMusic.isSel = data.isOpenMusic;
        toggleVoice.isSel = data.isOpenVoice;
    }

    public override void ShowMe()
    {
        base.ShowMe();
        
        UpdatePanelInfo();
    }

    public override void HideMe()
    {
        base.HideMe();
        
        Time.timeScale = 1;
    }
}
