using System.Collections;
using Framework.EventBus;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.SceneManagement;

namespace D_Project.Framework
{
    /// <summary>
    /// 场景切换管理器
    /// </summary>
    public class SceneLoadManager : BaseManager<SceneLoadManager>
    {
        private SceneLoadManager()
        {
            
        }

        /// <summary>
        /// 同步切换场景方法
        /// </summary>
        /// <param name="name">目标场景的名字</param>
        /// <param name="callback">回调函数</param>
        public void LoadScene(string name, UnityAction callback = null)
        {
            PoolManager.Instance.ClearPool();
            System.GC.Collect();
            System.GC.WaitForPendingFinalizers();//等待回收完成

            SceneManager.LoadScene(name);
            
            callback?.Invoke();
            callback = null;
        }

        /// <summary>
        /// 异步切换场景的方法
        /// </summary>
        /// <param name="name">目标场景的名字</param>
        /// <param name="callback">回调函数</param>
        public void LoadSceneAsync(string name, UnityAction callback)
        {
            MonoManager.Instance.StartCoroutine(ReallyLoadSceneAsync(name, callback));
        }

        private IEnumerator ReallyLoadSceneAsync(string name, UnityAction callback)
        {
            PoolManager.Instance.ClearPool();
            System.GC.Collect();
            System.GC.WaitForPendingFinalizers();

            var ao = SceneManager.LoadSceneAsync(name);
            if (ao == null)
            {
                Debug.LogError($"[SceneMgr] 未找到名为 {name} 的场景");
                yield break;
            }
            
            //不停的在协同程序中每帧检测是否加载结束 如果加载没有结束就会一直进这个循环每帧执行了
            while (!ao.isDone)
            {
                EventBus.Instance.EventTrigger<float>(E_EventType.E_SceneLoadChange, ao.progress);
                yield return null;
            }
            
            //避免最后一帧直接结束了 没有同步1出去
            EventBus.Instance.EventTrigger<float>(E_EventType.E_SceneLoadChange, 1);
            
            callback?.Invoke();
            callback = null;
        }
    }
}