using System.Collections.Generic;
using UnityEngine;

namespace D_Project.Framework
{
    /// <summary>
    /// 抽屉对象
    /// </summary>
    public class PoolData
    {
        /// <summary>
        /// 存储抽屉中对象 记录的是没有在使用的对象
        /// </summary>
        private readonly Stack<GameObject> unUsedStack = new();

        /// <summary>
        /// 存储抽屉中对象 记录的是正在使用的对象
        /// </summary>
        private readonly List<GameObject> usingList = new();

        //该抽屉中所装对象数量的最大上限
        private readonly int maxCount;

        //若要开启布局管理 此为该抽屉对象的根物体
        private readonly GameObject rootObj;

        //获取容器中对象的数量
        public int UnUsedCount => unUsedStack.Count;
        public int UsingCount => usingList.Count;

        //NeedCreat判断正在使用中对象数量是否少于最大允许数量 若满足条件则返回true
        //注意：此判断是在UnUsedStack中无未使用资源时判断的
        public bool NeedCreate => usingList.Count < maxCount;

        /// <summary>
        /// 初始化构造函数
        /// </summary>
        /// <param name="poolRoot">缓存池父对象</param>
        /// <param name="rootObjName">抽屉父对象名字</param>
        /// <param name="usingObj">创建抽屉同时创建的对象</param>
        public PoolData(GameObject poolRoot, string rootObjName, GameObject usingObj)
        {
            if (PoolManager.IsOpenLayout)
            {
                rootObj = new GameObject(rootObjName);
                rootObj.transform.SetParent(poolRoot.transform);
            }
            
            //创建抽屉时应将创建的对象记录到使用中容器中
            PushUsingList(usingObj);

            var poolObj = usingObj.GetComponent<PoolObj>();
            if (poolObj == null)
            {
                Debug.LogError("[PoolManager] 请为使用缓存池功能的预设体对象挂载PoolObj脚本");
                return;
            }

            //记录数量上限
            maxCount = poolObj.maxNum;
        }

        /// <summary>
        /// 从抽屉中弹出数据对象
        /// </summary>
        /// <returns>弹出的对象</returns>
        public GameObject Pop()
        {
            GameObject obj;
            
            //当有未使用的对象时
            if (UnUsedCount > 0)
            {
                obj = unUsedStack.Pop();
                usingList.Add(obj);
            }
            //当对象都在使用中时
            else
            {
                //取索引值为0的对象 代表的是使用时间最长的对象
                obj = usingList[0];
                //从使用列表中移除
                usingList.RemoveAt(0);
                //加到末尾表示最新的使用中对象
                usingList.Add(obj);
            }
            
            obj.SetActive(true);
            if (PoolManager.IsOpenLayout)
            {
                obj.transform.SetParent(null);
            }

            return obj;
        }

        /// <summary>
        /// 将物体放入到抽屉中
        /// </summary>
        /// <param name="obj">要放入抽屉中的对象</param>
        public void Push(GameObject obj)
        {
            obj.SetActive(false);
            if (PoolManager.IsOpenLayout)
            {
                obj.transform.SetParent(rootObj.transform);
            }
            
            unUsedStack.Push(obj);
            usingList.Remove(obj);
        }

        /// <summary>
        /// 将对象记录到使用中的容器中
        /// </summary>
        /// <param name="obj">要压入的对象</param>
        public void PushUsingList(GameObject obj)
        {
            usingList.Add(obj);
        }
    }
}