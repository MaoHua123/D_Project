using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

namespace D_Project.Framework
{
    /// <summary>
    /// 资源信息基类 主要用于里式替换原则 父类容器装子类对象
    /// </summary>
    public abstract class ResInfoBase
    {
        //引用计数
        public int refCount;
    }

    /// <summary>
    /// 资源信息对象 主要用于存储资源信息 异步加载委托信息 异步加载 协程信息
    /// </summary>
    /// <typeparam name="T">资源类型</typeparam>
    public class ResInfo<T> : ResInfoBase
    {
        //资源
        public T asset;

        /// <summary>
        /// 用于异步加载结束后 传递资源到外部的委托
        /// </summary>
        public UnityAction<T> callback;

        //用于存储异步加载时 开启的协同程序
        public Coroutine coroutine;

        //决定引用计数为0时 是否真正需要移除
        public bool isDel;

        public void AddRefCount()
        {
            ++refCount;
        }

        public void SubRefCount()
        {
            --refCount;
            if (refCount < 0)
            {
                Debug.LogError("[ResManager] 引用计数小于0，请检查使用和卸载是否配对执行");
            }
        }
    }
    
    /// <summary>
    /// Resources 资源加载模块管理器
    /// </summary>
    public class ResourcesManager : BaseManager<ResourcesManager>
    {
        /// <summary>
        /// 用于存储加载过的资源或正在加载中的资源的容器
        /// </summary>
        private readonly Dictionary<string, ResInfoBase> resDic = new();
        
        private ResourcesManager()
        {
            
        }

        /// <summary>
        /// 同步加载Resources下资源的方法
        /// </summary>
        /// <param name="path">要加载资源的路径</param>
        /// <typeparam name="T">要加载资源的类型</typeparam>
        /// <returns></returns>
        public T Load<T>(string path) where T : Object
        {
            var resName = path + "_" + typeof(T).Name;
            ResInfo<T> resInfo;
            //字典中不存在资源时
            if (!resDic.TryGetValue(resName, out _))
            {
                //直接同步加载 且记录资源信息到字典中
                var res = Resources.Load<T>(path);
                resInfo = new ResInfo<T>();
                resInfo.asset = res;
                //引用计数增加
                resInfo.AddRefCount();
                resDic.Add(resName, resInfo);
                return res;
            }
            
            //字典中存在资源时
            //从字典中取出记录
            resInfo = resDic[resName] as ResInfo<T>;
            if (resInfo == null)
            {
                Debug.Log("[ResManager] 转换失败");
                return null;
            }
            //引用计数增加
            resInfo.AddRefCount();
            
            //当存在异步加载且还在加载中
            if (resInfo.asset == null)
            {
                //停止异步加载
                MonoManager.Instance.StopCoroutine(resInfo.coroutine);
                //直接采用同步加载方式加载
                var res = Resources.Load<T>(path);
                resInfo.asset = res;
                //把那些等待异步加载结束的委托执行了
                resInfo.callback?.Invoke(res);
                //回调结束 异步加载也听了 清除无用的引用
                resInfo.callback = null;
                resInfo.coroutine = null;

                return res;
            }
            
            //若已经加载结束 直接使用
            return resInfo.asset;
        }

        /// <summary>
        /// 异步加载Resources下资源的方法
        /// </summary>
        /// <param name="path">要加载资源的路径</param>
        /// <param name="callback">当异步加载资源结束后调用的回调函数</param>
        /// <typeparam name="T">要加载资源的类型</typeparam>
        public void LoadAsync<T>(string path, UnityAction<T> callback) where T : Object
        {
            var resName = path + "_" + typeof(T).Name;
            ResInfo<T> resInfo;
            //当字典中不存在资源时
            if (!resDic.TryGetValue(resName, out _))
            {
                resInfo = new ResInfo<T>();
                //引用计数增加
                resInfo.AddRefCount();
                //将资源记录到字典中（资源还未加载成功）
                resDic.Add(resName, resInfo);
                //记录传入的委托函数 加载完成时使用
                resInfo.callback += callback;
                //开启协程去进行异步加载 记录协同程序
                resInfo.coroutine = MonoManager.Instance.StartCoroutine(ReallyLoadAsync<T>(path));
            }
            else
            {
                //从字典中取出资源信息
                resInfo = resDic[resName] as ResInfo<T>;
                if (resInfo == null)
                {
                    Debug.LogError("[ResMgr] 转换失败");
                    return;
                }
                //引用计数增加
                resInfo.AddRefCount();
                //若资源还未加载玩 意味着还在进行异步加载
                if (resInfo.asset == null)
                {
                    resInfo.callback += callback;
                }
                else
                {
                    callback?.Invoke(resInfo.asset);
                }
            }
        }

        /// <summary>
        /// 指定卸载一个资源
        /// </summary>
        /// <param name="path">要卸载资源的路径</param>
        /// <param name="isDel">当引用计数归 0 时，是否要真的把资源从内存卸载掉</param>
        /// <param name="callback">要卸载的回调函数，须与加载时的一样</param>
        /// <param name="isSub">是否要引用计数减1</param>
        /// <typeparam name="T">要卸载的资源的类型</typeparam>
        public void UnloadAsset<T>(string path, bool isDel = false, UnityAction<T> callback = null, bool isSub = true)
        {
            var resName = path + "_" + typeof(T).Name;
            //判断是否存在对应资源
            if (resDic.TryGetValue(resName, out _))
            {
                var resInfo = resDic[resName] as ResInfo<T>;
                if (resInfo == null)
                {
                    Debug.LogError("[ResMgr] 转换失败");
                    return;
                }
                //引用计数-1
                if (isSub)
                {
                    resInfo.SubRefCount();
                }
                //记录 引用计数为0时  是否马上移除标签
                resInfo.isDel = isDel;
                //资源已经加载结束 
                if (resInfo.asset != null && resInfo.refCount == 0 && resInfo.isDel)
                {
                    //从字典移除
                    resDic.Remove(resName);
                    //卸载资源
                    Resources.UnloadAsset(resInfo.asset as Object);
                }
                else if (resInfo.asset == null)//资源正在异步加载中
                {
                    if (callback != null)
                    {
                        resInfo.callback -= callback;
                    }
                }
            }
        }

        /// <summary>
        /// 异步卸载没有使用的Resources相关的资源(清除字典中引用计数为0的资源)
        /// </summary>
        /// <param name="callback">卸载未使用资源后的回调函数</param>
        public void UnloadUnusedAssets(UnityAction callback)
        {
            MonoManager.Instance.StartCoroutine(ReallyUnloadUnusedAssets(callback));
        }

        /// <summary>
        /// 获取当前某个资源的引用计数
        /// </summary>
        /// <param name="path">资源路径</param>
        /// <typeparam name="T">资源类型</typeparam>
        /// <returns>计数数量</returns>
        public int GetRefCount<T>(string path)
        {
            var resName = path + "_" + typeof(T).Name;
            if (resDic.TryGetValue(resName, out var value))
            {
                if (value is ResInfo<T> resInfo)
                {
                    return resInfo.refCount;
                }
            }
            return 0;
        }

        /// <summary>
        /// 清空字典(并且移除未使用的资源)
        /// </summary>
        /// <param name="callback">清空字典后的回调函数</param>
        public void ClearDic(UnityAction callback)
        {
            MonoManager.Instance.StartCoroutine(ReallyClearDic(callback));
        }

        #region 内部私有方法

        private IEnumerator ReallyLoadAsync<T>(string path) where T : Object
        {
            //异步加载资源
            var resourceRequest = Resources.LoadAsync<T>(path);
            yield return resourceRequest;

            var resName = path + "_" + typeof(T).Name;
            //资源加载结束后 将资源传到外部的委托函数去进行使用
            if (resDic.TryGetValue(resName, out var value))
            {
                var resInfo = value as ResInfo<T>;
                if (resInfo == null)
                {
                    Debug.LogError("[ResManager] 转换失败");
                    yield break;
                }
                //取出资源信息 并记录加载完成的资源
                resInfo.asset = resourceRequest.asset as T;
                
                //若发现需要删除 再去移除资源
                //引用计数为0 才去移除
                if (resInfo.refCount == 0)
                {
                    UnloadAsset<T>(path, resInfo.isDel, null, false);
                }
                else
                {
                    //将加载完成的资源传递出去
                    resInfo.callback?.Invoke(resInfo.asset);

                    resInfo.callback = null;
                    resInfo.coroutine = null;
                }
            }
        }

        private IEnumerator ReallyUnloadUnusedAssets(UnityAction callback)
        {
            //在真正移除不使用的资源之前 应该把记录的那些 「引用计数为0」 的资源移除掉
            var list = new List<string>();
            foreach (var resName in resDic.Keys)
            {
                if (resDic[resName].refCount == 0)
                {
                    list.Add(resName);
                }
            }
            foreach (var value in list)
            {
                resDic.Remove(value);
            }

            var ao = Resources.UnloadUnusedAssets();
            yield return ao;
            //卸载完成后 通知外部
            callback?.Invoke();
        }

        private IEnumerator ReallyClearDic(UnityAction callback)
        {
            resDic.Clear();
            var ao = Resources.UnloadUnusedAssets();
            yield return ao;
            //卸载完成后通知外部
            callback?.Invoke();
        }

        #endregion
    }
}