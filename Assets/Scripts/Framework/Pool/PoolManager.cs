using System.Collections.Generic;
using UnityEngine;

namespace D_Project.Framework
{
    /// <summary>
    /// 缓存池模块管理器
    /// </summary>
    public class PoolManager : BaseManager<PoolManager>
    {
        //是否开启布局功能
        public static bool IsOpenLayout
        {
            get
            {
#if UNITY_EDITOR
            return true;
#else
            return false;
#endif
            }
        }

        /// <summary>
        /// 用于存储GameObject对象
        /// Key:抽屉名字 Value：抽屉对象
        /// </summary>
        private readonly Dictionary<string, PoolData> poolDic = new();

        //池子根对象
        private GameObject poolRootObj;

        private PoolManager()
        {
            if (poolRootObj == null && IsOpenLayout)
            {
                poolRootObj = new GameObject("Pool");
            }
        }

        /// <summary>
        /// 从缓存池里拿东西的方法
        /// </summary>
        /// <param name="name">抽屉容器的名字（填入Resources下 文件夹名/文件名）</param>
        /// <returns>从抽屉中拿出的对象</returns>
        public GameObject GetObj(string name)
        {
            if (poolRootObj == null && IsOpenLayout)
            {
                poolRootObj = new GameObject("Pool");
            }

            GameObject obj;

            //若没有相关抽屉 或者
            //目标抽屉的未使用栈中无资源且满足创建条件
            if (!poolDic.ContainsKey(name) || (poolDic[name].UnUsedCount == 0 && poolDic[name].NeedCreate))
            {
                //动态创建对象
                obj = GameObject.Instantiate(Resources.Load<GameObject>(name));
                obj.name = name;
                
                //创建抽屉
                if (!poolDic.TryGetValue(name, out var value))
                {
                    poolDic.Add(name, new PoolData(poolRootObj, name, obj));
                }
                else
                {
                    value.PushUsingList(obj);
                }
            }
            else
            {
                obj = poolDic[name].Pop();
            }

            return obj;
        }

        /// <summary>
        /// 从缓存池里放东西的方法
        /// </summary>
        /// <param name="obj">要放进去的对象</param>
        public void PushObj(GameObject obj)
        {
            poolDic[obj.name].Push(obj);
        }

        /// <summary>
        /// 清理整个缓存池中的数据
        /// 主要是切场景时使用
        /// </summary>
        public void ClearPool()
        {
            poolDic.Clear();
            poolRootObj = null;
        }
    }
}