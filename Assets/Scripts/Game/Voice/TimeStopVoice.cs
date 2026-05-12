using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TimeStopVoice : MonoBehaviour
{
    public static TimeStopVoice instance;
    public static TimeStopVoice Instance => instance;

    AudioSource audio;
    void Awake()
    {
        instance = this;
        audio = GetComponent<AudioSource>();
    }

    
    public void Play()
    {
        audio.volume = GameDataMgr.Instance.musicData.VoiceValue;
            
        audio.mute = !GameDataMgr.Instance.musicData.isOpenVoice;
            
        audio.Play();
    }
}
