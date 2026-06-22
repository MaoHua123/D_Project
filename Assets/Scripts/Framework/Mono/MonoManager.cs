using UnityEngine.Events;

namespace D_Project.Framework
{
    /// <summary>
    /// 公共Mono模块管理器
    /// 让不继承MonoBehaviour的脚本也可以实现如下功能
    /// 1.执行帧更新或定时更新
    /// 2.执行协同程序
    /// 可以统一执行管理帧更新和形式更新（无论继不继承MonoBehaviour）
    /// </summary>
    public class MonoManager : PersistentMonoSingleton<MonoManager>
    {
        private event UnityAction updateEvent;
        private event UnityAction fixedUpdateEvent;
        private event UnityAction lateUpdateEvent;

        private void Update()
        {
            updateEvent?.Invoke();
        }

        private void FixedUpdate()
        {
            fixedUpdateEvent?.Invoke();
        }

        private void LateUpdate()
        {
            lateUpdateEvent?.Invoke();
        }

        #region 对外公共方法

        /// <summary>
        /// 添加Update帧更新监听函数
        /// </summary>
        /// <param name="updateFun"></param>
        public void AddUpdateListener(UnityAction updateFun)
        {
            updateEvent += updateFun;
        }
        
        /// <summary>
        /// 移除Update帧更新监听函数
        /// </summary>
        /// <param name="updateFun"></param>
        public void RemoveUpdateListener(UnityAction updateFun)
        {
            updateEvent -= updateFun;
        }
        
        /// <summary>
        /// 添加FixedUpdate帧更新监听函数
        /// </summary>
        /// <param name="fixedUpdateFun"></param>
        public void AddFixedUpdateListener(UnityAction fixedUpdateFun)
        {
            fixedUpdateEvent += fixedUpdateFun;
        }
        
        /// <summary>
        /// 移除FixedUpdate帧更新监听函数
        /// </summary>
        /// <param name="fixedUpdateFun"></param>
        public void RemoveFixedUpdateListener(UnityAction fixedUpdateFun)
        {
            fixedUpdateEvent -= fixedUpdateFun;
        }
        
        /// <summary>
        /// 添加LateUpdate帧更新监听函数
        /// </summary>
        /// <param name="lateUpdateFun"></param>
        public void AddLateUpdateListener(UnityAction lateUpdateFun)
        {
            lateUpdateEvent += lateUpdateFun;
        }
        
        /// <summary>
        /// 移除LateUpdate帧更新监听函数
        /// </summary>
        /// <param name="lateUpdateFun"></param>
        public void RemoveLateUpdateListener(UnityAction lateUpdateFun)
        {
            lateUpdateEvent -= lateUpdateFun;
        }

        #endregion
    }
}