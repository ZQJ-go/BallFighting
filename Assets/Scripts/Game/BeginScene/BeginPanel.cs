using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class BeginPanel : Basepanel<BeginPanel>
{
    // Start is called before the first frame update

    public CustomGUIButton btnBegin;
    public CustomGUIButton btnSetting;
    public CustomGUIButton btnQuit;
    public CustomGUIButton btnRank;
    void Start()
    {
        btnBegin.clickEvent += () =>
        {
            // 关键：切换场景前，恢复全局渲染设置为正常亮度
            RenderSettings.ambientLight = new Color(0.8f, 0.8f, 0.8f); // 明亮浅灰
            RenderSettings.skybox = null; // 若 GameScene 用自己的天空盒，这里重置为空
            RenderSettings.fog = false; // 关闭可能的暗雾效
            
            // 1. 隐藏鼠标图标
            Cursor.visible = false;
            // 2. 锁定鼠标到屏幕中心（防止鼠标移动出游戏窗口）
            Cursor.lockState = CursorLockMode.Locked;
            
            SceneManager.LoadScene("GameScene");
            
        };
        btnSetting.clickEvent += () =>
        {
            SettingPanel.Instance.ShowMe();
            HideMe();
        };
        btnQuit.clickEvent += () =>
        {
            Application.Quit();
        };
        btnRank.clickEvent += () =>
        {
            RankPanel.Instance.ShowMe();
            HideMe();
        };
    }


}
