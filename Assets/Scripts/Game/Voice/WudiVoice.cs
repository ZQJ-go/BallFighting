using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WudiVoice : MonoBehaviour
{
    public static WudiVoice instance;
    public static WudiVoice Instance => instance;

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
