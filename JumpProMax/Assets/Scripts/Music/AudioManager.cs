using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public enum SoundType
{
    PlayerShoot,   // 玩家射击音效
    EmenyDeath,     // 敌人死亡音效
    PlayerHit,//玩家受击音效
    PlayerFall,//玩家跌落音效
    PlayerDash,//玩家冲刺
    PlayerDeath,//玩家死亡音效
    PlayerJump,// 玩家跳跃音效
    CollectFruit,    //收集水果音效
    GunFire,         //开枪音效
    GassWalk,//草地行走
    Run,
    Jump,//跳跃
    Fall,
    BasicAttack,
    RemoteAttack,
    
}


[System.Serializable]
public class Sound
{
    public SoundType type;         // 音效类型标识
    public AudioClip clip;         // 音效文件引用
    [Range(0f, 1000f)] public float volume = 2f;  // 音效基础音量 (0-1范围)
    [Range(0.1f, 3f)] public float pitch = 1f; // 音效音调 (0.1-3范围)
    public bool loop = false;      // 是否循环播放
    [HideInInspector] public AudioSource source; // 关联的AudioSource组件
}


//音效管理器类
//负责全局音效的加载、播放和管理,使用单例模式确保全局唯一访问点

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance { get; private set; } // 单例实例

    [SerializeField] private List<Sound> sounds = new List<Sound>(); // 所有音效配置列表

    [Header("全局设置")]
    [SerializeField] private float globalVolume = 1f; // 全局音量控制器
    [SerializeField] private bool mute = false;       // 全局静音开关

    void Awake()
    {
        // 单例模式实现 - 确保全局只有一个AudioManager实例
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject); // 跨场景保留
        }
        else
        {
            Destroy(gameObject); // 销毁重复实例
            return;
        }

        // 为每个配置的音效创建AudioSource组件
        foreach (Sound s in sounds)
        {
            // 创建新的AudioSource组件
            s.source = gameObject.AddComponent<AudioSource>();

            // 配置AudioSource属性
            s.source.clip = s.clip;                   // 设置音频剪辑
            s.source.volume = s.volume * globalVolume; // 应用基础音量和全局音量
            s.source.pitch = s.pitch;                 // 设置音调
            s.source.loop = s.loop;                   // 设置循环模式
        }
    }


    // Update生命周期方法
    //实时更新所有音效的全局设置

    void Update()
    {
        // 遍历所有音效，应用全局设置
        foreach (Sound s in sounds)
        {
            if (s.source != null)
            {
                // 应用全局音量（基础音量 * 全局音量）
                s.source.volume = s.volume * globalVolume;

                // 应用全局静音设置
                s.source.mute = mute;
            }
        }
    }

    // ====================== 核心音效控制方法 ====================== //
    // 播放指定类型的音效
    //<param name="type">要播放的音效类型</param>
    public void PlaySound(SoundType type)
    {
        // 在音效列表中查找匹配类型
        Sound s = sounds.Find(sound => sound.type == type);

        // 如果找不到对应音效类型，输出警告
        if (s == null)
        {
            //Debug.LogWarning("Sound type not found: " + type);
            return;
        }

        // 播放音效
        s.source.Play();
    }

    // 停止播放指定类型的音效
    //<param name="type">要停止的音效类型</param>
    public void StopSound(SoundType type)
    {
        Sound s = sounds.Find(sound => sound.type == type);
        if (s == null)
        {
           // Debug.LogWarning("Sound type not found: " + type);
            return;
        }

        s.source.Stop(); // 停止播放
    }


    //暂停播放指定类型的音效
    // <param name="type">要暂停的音效类型</param>
    public void PauseSound(SoundType type)
    {
        Sound s = sounds.Find(sound => sound.type == type);
        if (s == null)
        {
            Debug.LogWarning("Sound type not found: " + type);
            return;
        }

        s.source.Pause(); // 暂停播放
    }

    // ====================== 全局设置控制方法 ====================== //

    //设置全局音量
    //<param name="volume">音量值 (0-1范围)</param>
    public void SetGlobalVolume(float volume)
    {
        // 确保音量在合法范围内
        globalVolume = Mathf.Clamp01(volume);
    }

    // 切换全局静音状态
    public void ToggleMute()
    {
        mute = !mute; // 切换静音状态
    }

    // ====================== 音效状态查询方法 ====================== //
    //<param name="type">要检查的音效类型</param>
    // <returns>是否正在播放</returns>
    public bool IsPlaying(SoundType type)
    {
        Sound s = sounds.Find(sound => sound.type == type);
        if (s == null)
        {
            Debug.LogWarning("Sound type not found: " + type);
            return false;
        }

        return s.source.isPlaying; // 返回播放状态
    }

    // 获取指定音效的时长
    //<param name="type">音效类型</param>
    // <returns>音效时长(秒)</returns>
    public float GetSoundLength(SoundType type)
    {
        Sound s = sounds.Find(sound => sound.type == type);
        if (s == null)
        {
            Debug.LogWarning("Sound type not found: " + type);
            return 0f;
        }

        return s.clip.length; // 返回音频剪辑长度
    }

    // 获取指定音效的AudioSource组件
    // <param name="type">音效类型</param>
    //<returns>AudioSource组件引用</returns>
    public AudioSource GetAudioSource(SoundType type)
    {
        Sound s = sounds.Find(sound => sound.type == type);
        if (s == null)
        {
            Debug.LogWarning("Sound type not found: " + type);
            return null;
        }

        return s.source; // 返回AudioSource组件
    }

    // ====================== 运行时音效管理 ====================== //
    // 运行时添加新音效
    //<param name="newSound">要添加的新音效配置</param>
    public void AddSound(Sound newSound)
    {
        // 检查是否已存在相同类型的音效
        if (sounds.Exists(s => s.type == newSound.type))
        {
            Debug.LogWarning("Sound type already exists: " + newSound.type);
            return;
        }

        // 为新音效创建AudioSource组件
        newSound.source = gameObject.AddComponent<AudioSource>();

        // 配置AudioSource属性
        newSound.source.clip = newSound.clip;
        newSound.source.volume = newSound.volume * globalVolume;
        newSound.source.pitch = newSound.pitch;
        newSound.source.loop = newSound.loop;

        // 添加到音效列表
        sounds.Add(newSound);
    }

    /// <summary>
    /// 移除指定类型的音效
    /// </summary>
    /// <param name="type">要移除的音效类型</param>
    public void RemoveSound(SoundType type)
    {
        // 查找要移除的音效
        Sound s = sounds.Find(sound => sound.type == type);
        if (s == null)
        {
            Debug.LogWarning("Sound type not found: " + type);
            return;
        }

        // 销毁关联的AudioSource组件
        Destroy(s.source);

        // 从音效列表中移除
        sounds.Remove(s);
    }

    // ====================== 辅助方法 ====================== //
    /// 获取当前全局音量值
    /// <returns>当前全局音量 (0-1)</returns>
    public float GetGlobalVolume()
    {
        return globalVolume;
    }


    // 获取当前静音状态
    /// <returns>是否处于静音状态</returns>
    public bool IsMuted()
    {
        return mute;
    }
}