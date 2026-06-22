using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

namespace D_Project.Framework
{
    /// <summary>
    /// 用于加载指定AB包内的指定资源（本地加载专用streamingAssetsPath）
    /// </summary>
    public class ABManager : PersistentMonoSingleton<ABManager>
    {
        /// <summary>
        /// 存储已经加载的AB包
        /// Key:AB包名字 Value:AB包
        /// </summary>
        private readonly Dictionary<string, AssetBundle> abDic = new();
        
        //主包
        private AssetBundle mainAB;
        
        //主包依赖获取配置文件
        private AssetBundleManifest manifest;

        /// <summary>
        /// 获取AB包加载路径
        /// </summary>
        private string PathUrl => Application.streamingAssetsPath + "/";

        private string MainABName
        {
            get
            {
#if UNITY_IOS
            return "IOS";
#elif UNITY_ANDROID
            return "Android"
#else
            return "PC";
#endif
            }
        }

        /// <summary>
        /// 加载主包及其配置文件
        /// </summary>
        private void LoadMainAB()
        {
            if (mainAB == null)
            {
                mainAB = AssetBundle.LoadFromFile(PathUrl + MainABName);
                manifest = mainAB.LoadAsset<AssetBundleManifest>("AssetBundleManifest");
            }
        }

        /// <summary>
        /// 加载指定包的依赖包
        /// </summary>
        /// <param name="abName">指定包</param>
        private void LoadDependencies(string abName)
        {
            //加载主包及其配置文件
            LoadMainAB();
            var strings = manifest.GetAllDependencies(abName);
            foreach (var value in strings)
            {
                if (!abDic.TryGetValue(value, out _))
                {
                    var ab = AssetBundle.LoadFromFile(PathUrl + value);
                    abDic.Add(value, ab);
                }
            }
        }

        /// <summary>
        /// 泛型异步加载资源方法（默认异步加载，可传参数同步加载）
        /// </summary>
        /// <param name="abName">资源所在AB包的名字</param>
        /// <param name="resName">目标资源的名字</param>
        /// <param name="callback">回调函数（参数传入加载好的资源）</param>
        /// <param name="isSync">是否开启同步加载</param>
        /// <typeparam name="T">加载资源的类型</typeparam>
        public void LoadResAsync<T>(string abName, string resName, UnityAction<T> callback, bool isSync = false)
            where T : Object
        {
            StartCoroutine(ReallyLoadResAsync(abName, resName, callback, isSync));
        }
        
        private IEnumerator ReallyLoadResAsync<T>(string abName, string resName, UnityAction<T> callback, bool isSync = false)
            where T : Object
            {
                //加载主包及其配置文件
                LoadMainAB();
                //获取依赖包
                var strings = manifest.GetAllDependencies(abName);
                foreach (var value in strings)
                {
                    //还没有加载过该AB包
                    if (!abDic.TryGetValue(value, out _))
                    {
                        //同步加载
                        if (isSync)
                        {
                            var ab = AssetBundle.LoadFromFile(PathUrl + value);
                            abDic.Add(value, ab);
                        }
                        //异步加载
                        else
                        {
                            //一开始异步加载 就记录 如果此时的记录中的值 是null 那证明这个ab包正在被异步加载
                            abDic.Add(value, null);
                            var req = AssetBundle.LoadFromFileAsync(PathUrl + value);
                            yield return req;
                            //异步加载结束后 再替换之前的null  这时 不为null 就证明加载结束了
                            abDic[value] = req.assetBundle;
                        }
                    }
                    //就证明 字典中已经记录了一个AB包相关信息了
                    else
                    {
                        //如果字典中记录的信息是null 那就证明正在加载中
                        //我们只需要等待它加载结束 就可以继续执行后面的代码了
                        while (abDic[value] == null) 
                            //只要发现正在加载中 就不停的等待一帧 下一帧再进行判断
                        {
                            yield return 0;
                        }
                    }
                }
                
                //加载目标包
                if (!abDic.TryGetValue(abName, out _))
                {
                    //同步加载
                    if (isSync)
                    {
                        var ab = AssetBundle.LoadFromFile(PathUrl + abName);
                        abDic.Add(abName, ab);
                    }
                    else
                    {
                        //一开始异步加载 就记录 如果此时的记录中的值 是null 那证明这个ab包正在被异步加载
                        abDic.Add(abName, null);
                        var req = AssetBundle.LoadFromFileAsync(PathUrl + abName);
                        yield return req;
                        //异步加载结束后 再替换之前的null  这时 不为null 就证明加载结束了
                        abDic[abName] = req.assetBundle;
                    }
                }
                else
                {
                    //如果字典中记录的信息是null 那就证明正在加载中
                    //我们只需要等待它加载结束 就可以继续执行后面的代码了
                    while (abDic[abName] == null)
                        //只要发现正在加载中 就不停的等待一帧 下一帧再进行判断
                    {
                        yield return 0;
                    }
                }

                //同步加载AB包中的资源
                if (isSync)
                {
                    //即使是同步加载 也需要使用回调函数传给外部进行使用
                    var res = abDic[abName].LoadAsset<T>(resName);
                    callback(res);
                }
                //异步加载包中资源
                else
                {
                    var abq = abDic[abName].LoadAssetAsync<T>(resName);
                    yield return abq;

                    callback(abq.asset as T);
                }
            }

        /// <summary>
        /// 卸载AB包
        /// </summary>
        /// <param name="abName">AB包的名字</param>
        /// <param name="callbackResult">回调函数(参数true代表卸载成功 false代表卸载失败)</param>
        public void UnLoadAB(string abName, UnityAction<bool> callbackResult)
        {
            if (abDic.TryGetValue(abName, out var value))
            {
                if (value == null)
                {
                    //代表正在异步加载 没有卸载成功
                    callbackResult(false);
                    return;
                }
                
                value.Unload(false);
                abDic.Remove(abName);
                //卸载成功
                callbackResult(true);
            }
        }
    }
}