using UnityEngine;
using UnityEngine.Events;

namespace D_Project.Framework
{
    /// <summary>
    /// 用于进行加载AB相关资源的整合 在开发中可以通过EditorResManager去加载对应资源进行测试
    /// </summary>
    public class ABResManager : BaseManager<ABResManager>
    {
        // 如果是true会通过EditorResMgr去加载 如果是false会通过ABMgr AB包的形式去加载
        // TODO:开发改true，测试改false
        private readonly bool isDebug = true;

        private ABResManager()
        {
            
        }

        /// <summary>
        /// 加载指定AB包中的指定资源
        /// 默认异步加载（可手动修改使其同步加载）
        /// </summary>
        /// <param name="abName">要加载AB包的名字</param>
        /// <param name="resName">目标资源名字</param>
        /// <param name="callback">回调函数</param>
        /// <param name="isSync">是否开启同步加载</param>
        /// <typeparam name="T">要加载资源的类型</typeparam>
        public void LoadResAsync<T>(string abName, string resName, UnityAction<T> callback, bool isSync = false)
            where T : Object
        {
#if UNITY_EDITOR
        if(isDebug)
        {
            //我们定义了一个AB包中资源的管理方法 对应文件夹名就是包名
            var res = EditorResManager.Instance.LoadEditorRes<T>($"{abName}/{resName}");
            callback.Invoke(res);
        }
        else
        {
            ABManager.Instance.LoadResAsync<T>(abName, resName, callback, isSync);
        }
#else
        ABManager.Instance.LoadResAsync<T>(abName, resName, callback, isSync);
#endif
        }
    }
}