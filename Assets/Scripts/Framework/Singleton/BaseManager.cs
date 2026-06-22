using System;
using System.Reflection;
using UnityEngine;

namespace D_Project.Framework
{
    /// <summary>
    /// 由不继承MonoBehaviour的类继承
    /// </summary>
    /// <typeparam name="T">类型</typeparam>
    public abstract class BaseManager<T> where T : class
    {
        private static T _instance;

        //专属私有锁
        private static readonly object _instanceLock = new();

        //判断单例模式对象是否为null
        protected bool InstanceIsNull => _instance == null;

        public static T Instance
        {
            get
            {
                if (_instance == null)
                {
                    lock (_instanceLock)
                    {
                        if (_instance == null)
                        {
                            var type = typeof(T);
                            var info = type.GetConstructor(BindingFlags.Instance | BindingFlags.NonPublic,
                                null,
                                Type.EmptyTypes,
                                null);
                            if (info != null)
                            {
                                _instance = info.Invoke(null) as T;
                            }
                            else
                            {
                                Debug.LogError($"[{type.Name}] 示例创建失败，请检查是否有无参私有构造函数");
                            }
                        }
                    }
                }

                return _instance;
            }
        }
    }
}