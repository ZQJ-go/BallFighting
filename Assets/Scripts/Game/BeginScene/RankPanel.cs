using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RankPanel : Basepanel<RankPanel>
{
    public CustomGUIButton btnClose;
    
    private List<CustomGUILabel> labRank = new List<CustomGUILabel>();
    private List<CustomGUILabel> labName = new List<CustomGUILabel>();
    private List<CustomGUILabel> labScore = new List<CustomGUILabel>();
    private List<CustomGUILabel> labTime = new List<CustomGUILabel>();
    private void Start()
    {
        for (int i = 1; i <= 5; i++)
        {
            
            labName.Add(this.transform.Find("Name (" + i.ToString() + ")").GetComponent<CustomGUILabel>());
            labScore.Add(this.transform.Find("Score (" + i.ToString() + ")").GetComponent<CustomGUILabel>());
            labTime.Add(this.transform.Find("Time (" + i.ToString() + ")").GetComponent<CustomGUILabel>());
        }
        // print(labRank.Count);
        //print(labName[0]);
        //print(labName[1]);
        // print(labScore.Count);
        // print(labTime.Count);
        btnClose.clickEvent += () =>
        {
            HideMe();
            BeginPanel.Instance.ShowMe();
        };
        
        //GameDataMgr.Instance.AddRankInfo("测试数据", 888, 666);
        
        HideMe();
    }

    public void UpdatePanelInfo()
    {
        List<RankInfo> list = GameDataMgr.Instance.rankData.list;
        print(list.Count);
        for (int i = 0; i < list.Count; i++)
        {
            labName[i].content.text = list[i].name;
            labScore[i].content.text = list[i].score.ToString();
            labTime[i].content.text = list[i].time.ToString();
        }
    }
    
    public override void ShowMe()
    {
        base.ShowMe();
        
        UpdatePanelInfo();
    }
}
