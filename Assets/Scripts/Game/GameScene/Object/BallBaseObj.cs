using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public abstract class BallBaseObj : MonoBehaviour
{
    public float volume;
    public float radius;
    public int count;
    public float speed;
    public float anglespeed;
    public float angle;

    public int score;
    public abstract void Move();

    public virtual void Eat(BallBaseObj other)
    {
        EnemyObj small = other.GetComponent<EnemyObj>();
        BigEnemyObj big = other.GetComponent<BigEnemyObj>();
        
        
        // 1. 吞噬后体积增加（当前体积 + 被吃球的体积）
        if (small != null)
        {
            radius += other.radius * 0.3f;
        }
        else if (big != null)
        {
            radius += other.radius * 0.1f;
        }
        
        // 2. 根据新体积计算新半径（球体体积公式：V = (4/3)πr³ → r = (3V/(4π))^(1/3)）
        volume = Mathf.PI * 4 / 3 * Mathf.Pow(radius, 3);
        // 3. 分数增加（获取被吃球的分数）
        score += other.score;
            
        // AudioSource audio = GetComponent<AudioSource>();
        //     
        // audio.volume = GameDataMgr.Instance.musicData.VoiceValue;
        //     
        // audio.mute = !GameDataMgr.Instance.musicData.isOpenVoice;
        //     
        // audio.Play();
        
    }

}
