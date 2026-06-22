using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Events;

namespace D_Project.Framework
{
    /// <summary>
    /// 音乐音效管理器
    /// </summary>
    public class MusicManager : BaseManager<MusicManager>
    {
        /// <summary>
        /// 管理正在播放的音效
        /// </summary>
        private readonly List<AudioSource> soundList = new();

        //背景音乐播放组件
        private AudioSource bgm;
        
        //背景音乐大小
        public float bgmValue = 0.1f;
        
        //音效是否播放
        private bool soundIsPlay = true;
        
        //音效音量大小
        public float soundValue = 0.1f;
        
        private MusicManager()
        {
            MonoManager.Instance.AddFixedUpdateListener(FixedUpdate);
        }

        private void FixedUpdate()
        {
            if (!soundIsPlay)
            {
                return;
            }
            //不停的遍历容器 检测有没有音效播放完毕 播放完了 就移除销毁它
            //为了避免边遍历边移除出问题 采用逆向遍历
            for (int i = soundList.Count - 1;i >= 0; --i)
            {
                if (!soundList[i].isPlaying)
                {
                    soundList[i].clip = null;
                    PoolManager.Instance.PushObj(soundList[i].gameObject);
                    soundList.RemoveAt(i);
                }
            }
        }

        /// <summary>
        /// 播放背景音乐
        /// </summary>
        /// <param name="name">目标背景音乐名字</param>
        public void PlayBGM(string name)
        {
            //动态创建播放背景音乐的组件 并且 不会过场景移除 
            //保证背景音乐在过场景时也能播放
            if (bgm == null)
            {
                var obj = new GameObject("BGMObj");
                GameObject.DontDestroyOnLoad(obj);
                bgm = obj.AddComponent<AudioSource>();
            }
            
            //根据传入的背景音乐名字 来播放背景音乐
            ABResManager.Instance.LoadResAsync<AudioClip>("music",name, clip =>
            {
                bgm.clip = clip;
                bgm.loop = true;
                bgm.volume = bgmValue;
                bgm.Play();
            });
        }

        /// <summary>
        /// 停止背景音乐
        /// </summary>
        public void StopBGM()
        {
            if (bgm == null)
            {
                return;
            }
            bgm.Stop();
        }

        /// <summary>
        /// 暂停背景音乐
        /// </summary>
        public void PauseBGM()
        {
            if (bgm == null)
            {
                return;
            }
            bgm.Pause();
        }

        /// <summary>
        /// 重新播放背景音乐
        /// </summary>
        /// <param name="name">目标背景音乐名字</param>
        public void ReplayBGM(string name)
        {
            StopBGM();
            PlayBGM(name);
        }

        /// <summary>
        /// 设置背景音乐大小
        /// </summary>
        /// <param name="volume">目标音量</param>
        public void ChangeBGMValue(float volume)
        {
            bgmValue = volume;
            if (bgm == null)
            {
                return;
            }
            bgm.volume = bgmValue;
        }

        /// <summary>
        /// 播放音效
        /// </summary>
        /// <param name="name">音效名字</param>
        /// <param name="isLoop">是否循环</param>
        /// <param name="isSync">是否同步加载</param>
        /// <param name="callback">加载结束后的回调</param>
        public void PlaySound(string name, bool isLoop = false, bool isSync = false,
            UnityAction<AudioSource> callback = null)
        {
            //加载音效资源 进行播放
            ABResManager.Instance.LoadResAsync<AudioClip>("sound", name, clip =>
            {
                //从缓存池中取出音效对象得到对应组件
                var source = PoolManager.Instance.GetObj("Sound/SoundObj").GetComponent<AudioSource>();
                //如果取出来的音效是之前正在使用的 我们先停止它
                source.Stop();

                source.clip = clip;
                source.loop = isLoop;
                source.volume = soundValue;
                source.Play();
                //存储容器 用于记录 方便之后判断是否停止
                //由于从缓存池中取出对象 有可能取出一个之前正在使用的（超上限时）
                //所以我们需要判断 容器中没有记录再去记录 不要重复去添加即可
                if (!soundList.Contains(source))
                {
                    soundList.Add(source);
                }
                //传递给外部使用
                callback?.Invoke(source);
            }, isSync);
        }
        
        /// <summary>
        /// 停止播放指定音效
        /// </summary>
        /// <param name="source">音效组件对象</param>
        public void StopSound(AudioSource source)
        {
            if (soundList.Contains(source))
            {
                //停止播放
                source.Stop();
                //从容器中移除
                soundList.Remove(source);
                //不用了 清空切片 避免占用
                source.clip = null;
                //放入缓存池
                PoolManager.Instance.PushObj(source.gameObject);
            }
        }
        
        /// <summary>
        /// 改变音效大小
        /// </summary>
        /// <param name="v">目标音量</param>
        public void ChangeSoundValue(float v)
        {
            soundValue = v;
            foreach (var value in soundList)
            {
                value.volume = v;
            }
        }

        /// <summary>
        /// 继续播放或者暂停所有音效
        /// </summary>
        /// <param name="isPlay">是否是继续播放 true为播放 false为暂停</param>
        public void PlayOrPauseAllSound(bool isPlay)
        {
            if (isPlay)
            {
                soundIsPlay = true;
                foreach (var value in soundList)
                {
                    value.Play();
                }
            }
            else
            {
                soundIsPlay = false;
                foreach (var value in soundList)
                {
                    value.Pause();
                }
            }
        }

        /// <summary>
        /// 清空音效相关记录 过场景时在清空缓存池之前去调用它!!!!!
        /// </summary>
        public void ClearSound()
        {
            foreach (var value in soundList)
            {
                value.Stop();
                value.clip = null;
                PoolManager.Instance.PushObj(value.gameObject);
            }
            
            //清空音效列表
            soundList.Clear();
        }
    }
}