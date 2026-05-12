using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameDataMgr
{
    private static GameDataMgr instance = new GameDataMgr();
    public static GameDataMgr Instance{get => instance;}
    
    public MusicData musicData;

    public RankList rankData;
    private GameDataMgr()
    {
        musicData = PlayerPrefsDataMgr.Instance.LoadData(typeof(MusicData),"Music") as MusicData;

        if (!musicData.notFirst)
        {
            musicData.notFirst = true;
            musicData.isOpenMusic = true;
            musicData.isOpenVoice = true;
            musicData.MusicValue = 1;
            musicData.VoiceValue = 1;
            PlayerPrefsDataMgr.Instance.SaveData(musicData, "Music");
        }
        //ClearRankData();
        rankData = PlayerPrefsDataMgr.Instance.LoadData(typeof(RankList),"Rank") as RankList;
    }

    public void OpenOrCloseMusic(bool isOpen)
    {
        musicData.isOpenMusic = isOpen;
        
        BKMusic.Instance.ChangeOpen(isOpen);
        
        PlayerPrefsDataMgr.Instance.SaveData(musicData, "Music");
    }

    public void OpenOrCloseVoice(bool isOpen)
    {
        musicData.isOpenVoice = isOpen;
        
        PlayerPrefsDataMgr.Instance.SaveData(musicData, "Music");
    }

    public void ChangeMusic(float value)
    {
        musicData.MusicValue = value;
        
        BKMusic.Instance.ChangeValue(value);
        
        PlayerPrefsDataMgr.Instance.SaveData(musicData, "Music");
    }

    public void ChangeVoice(float value)
    {
        musicData.VoiceValue = value;
        
        PlayerPrefsDataMgr.Instance.SaveData(musicData, "Music");
    }

    public void AddRankInfo(string rankName, int rankScore, float time)
    {
        rankData.list.Add(new RankInfo(rankName, rankScore, time));
        //排序
        rankData.list.Sort((a, b) => a.score > b.score ? -1 : 1);
        for (int i = rankData.list.Count - 1; i >= 5; i--)
        {
            rankData.list.RemoveAt(i);
        }
        PlayerPrefsDataMgr.Instance.SaveData(rankData, "Rank");
    }
    
    public void ClearRankData()
    {
        // 1. 避免空引用：先判断rankData和列表是否存在
        if (rankData != null && rankData.list != null)
        {
            rankData.list.Clear(); // 清空排行榜列表
            // 2. 同步保存到本地：确保下次加载时是清空后的状态
            PlayerPrefsDataMgr.Instance.SaveData(rankData, "Rank");
            Debug.Log("排行榜数据已清空");
        }
        else
        {
            Debug.LogWarning("排行榜数据为空，无需清空");
        }
    }
}
