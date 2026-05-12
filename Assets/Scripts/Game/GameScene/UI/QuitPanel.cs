using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class QuitPanel : Basepanel<QuitPanel>
{
    public CustomGUIButton btnYes;
    public CustomGUIButton btnNo;

    private void Start()
    {
        btnYes.clickEvent += () =>
        {
            SceneManager.LoadScene("BeginScene");
        };

        btnNo.clickEvent += () =>
        {
            // 1. 隐藏鼠标图标
            Cursor.visible = false;
            // 2. 锁定鼠标到屏幕中心（防止鼠标移动出游戏窗口）
            Cursor.lockState = CursorLockMode.Locked;
            
            HideMe();
        };
        
        HideMe();
    }

    public override void HideMe()
    {
        base.HideMe();
        Time.timeScale = 1;
    }
}
