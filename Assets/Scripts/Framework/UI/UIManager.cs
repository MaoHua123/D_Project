using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;

namespace D_Project.Framework
{
    /// <summary>
    /// 管理所有UI面板的管理器
    /// 注意：面板预设体名要和面板类名一致！！！！！
    /// </summary>
    public class UIManager : BaseManager<UIManager>
    {
        private readonly Transform bottomLayer;
        private readonly Transform middleLayer;
        private readonly Transform topLayer;
        private readonly Transform systemLayer;

        /// <summary>
        /// 用于存储所有面板对象
        /// </summary>
        private readonly Dictionary<string, BasePanelInfo> panelDic = new();

        private readonly Camera uiCamera;
        private readonly Canvas uiCanvas;
        private readonly EventSystem uiEventSystem;

        private UIManager()
        {
            uiCamera = GameObject.Instantiate(ResourcesManager.Instance.Load<GameObject>("UI/UICamera"))
                .GetComponent<Camera>();
            GameObject.DontDestroyOnLoad(uiCamera.gameObject);

            uiCanvas = GameObject.Instantiate(ResourcesManager.Instance.Load<GameObject>("UI/Canvas"))
                .GetComponent<Canvas>();
            uiCanvas.worldCamera = uiCamera;
            GameObject.DontDestroyOnLoad(uiCanvas.gameObject);

            uiEventSystem = GameObject.Instantiate(ResourcesManager.Instance.Load<GameObject>("UI/EventSystem"))
                .GetComponent<EventSystem>();
            GameObject.DontDestroyOnLoad(uiEventSystem.gameObject);
            
            //找到层级父对象
            bottomLayer = uiCanvas.transform.Find("Bottom");
            middleLayer = uiCanvas.transform.Find("Middle");
            topLayer = uiCanvas.transform.Find("Top");
            systemLayer = uiCanvas.transform.Find("System");
        }
        
        /// <summary>
        /// 获取对应层级的父对象
        /// </summary>
        /// <param name="layer">层级枚举值</param>
        /// <returns>对应的层级父对象</returns>
        private Transform GetLayerFather(E_UILayer layer)
        {
            switch (layer)
            {
                case E_UILayer.Bottom:
                    return bottomLayer;
                case E_UILayer.Middle:
                    return middleLayer;
                case E_UILayer.Top:
                    return topLayer;
                case E_UILayer.System:
                    return systemLayer;
                default:
                    return null;
            }
        }

        /// <summary>
        /// 显示面板
        /// </summary>
        /// <param name="layer">面板显示的层级</param>
        /// <param name="callback">由于可能是异步加载 因此通过委托回调的形式 将加载完成的面板传递出去进行使用 默认为空</param>
        /// <param name="isSync">是否采用同步加载 默认为false</param>
        /// <typeparam name="T">面板的类型</typeparam>
        public void ShowPanel<T>(E_UILayer layer = E_UILayer.Middle, UnityAction<T> callback = null,
            bool isSync = false) where T : BasePanel
        {
             //获取面板名 预设体名必须和面板类名一致 
            var panelName = typeof(T).Name;
            //存在面板
            if (panelDic.TryGetValue(panelName, out var rawInfo))
            {
                //取出字典中已经占好位置的数据
                var panelInfo = rawInfo as PanelInfo<T>;
                if (panelInfo == null)
                {
                    Debug.LogError($"[UIMgr] 面板信息类型转换失败：{panelName}，请检查字典数据类型");
                    return;
                }
                // 正在异步加载中
                if (panelInfo.panel == null)
                {
                    // 如果之前显示了又隐藏 现在又想显示 那么直接设为false
                    // 取消隐藏标记
                    panelInfo.isHide = false;

                    // 如果正在异步加载 应该等待它加载完毕 只需要记录回调函数 加载完后去调用即可
                    if (callback != null)
                    {
                        panelInfo.callback += callback;
                    }
                }
                else // 已经加载结束
                {
                    // 如果是失活状态 直接激活面板 就可以显示了
                    if (!panelInfo.panel.gameObject.activeSelf)
                    {
                        panelInfo.panel.gameObject.SetActive(true);
                    }

                    // 如果要显示面板 会执行一次面板的默认显示逻辑
                    panelInfo.panel.ShowMe();
                    // 如果存在回调 直接返回出去即可
                    callback?.Invoke(panelInfo.panel);
                }

                return;
            }

            // 不存在面板 先存入字典当中 占个位置 之后如果又显示 我才能得到字典中的信息进行判断
            panelDic.Add(panelName, new PanelInfo<T>(callback));

            // 不存在面板 加载面板
            ABResManager.Instance.LoadResAsync<GameObject>("ui", panelName, res =>
            {
                // 取出字典中已经占好位置的数据
                if (!panelDic.TryGetValue(panelName, out var info))
                {
                    // 字典里已经没有这个面板信息，直接返回
                    Debug.LogWarning($"[UIMgr] 字典中不存在面板信息：{panelName}，可能已被移除");
                    return;
                }
                
                var panelInfo = info as PanelInfo<T>;
                if (panelInfo == null)
                {
                    Debug.LogError($"[UIMgr] 面板信息类型转换失败：{panelName}，请检查字典数据类型");
                    return;
                }
                // 表示异步加载结束前 就想要隐藏该面板了 
                if (panelInfo.isHide)
                {
                    panelDic.Remove(panelName);
                    return;
                }

                // 层级的处理
                var father = GetLayerFather(layer);
                // 避免没有按指定规则传递层级参数 避免为空
                if (father == null)
                {
                    father = middleLayer;
                }
                // 将面板预设体创建到对应父对象下 并且保持 原来的 缩放大小
                var panelObj = GameObject.Instantiate(res, father, false);

                // 获取对应UI组件返回出去
                var panel = panelObj.GetComponent<T>();
                // 显示面板时执行的默认方法
                panel.ShowMe();
                // 传出去使用
                panelInfo.callback?.Invoke(panel);
                // 回调执行完 将其清空 避免内存泄漏
                panelInfo.callback = null;
                // 存储panel
                panelInfo.panel = panel;
            }, isSync);
        }

        /// <summary>
        /// 隐藏面板
        /// </summary>
        /// <param name="isDestory">是否销毁</param>
        /// <typeparam name="T">面板类型</typeparam>
        public void HidePanel<T>(bool isDestory = false) where T : BasePanel
        {
            var panelName = typeof(T).Name;
            if (!panelDic.TryGetValue(panelName, out var rawInfo))
            {
                Debug.LogWarning($"[UIMgr] 字典中不存在面板信息：{panelName}，可能已被移除");
                return;
            }

            var panelInfo = rawInfo as PanelInfo<T>;
            if (panelInfo == null)
            {
                Debug.LogError($"[UIMgr] 面板信息类型转换失败：{panelName}，请检查字典数据类型");
                return;
            }
            
            //但是正在加载中
            if (panelInfo.panel == null)
            {
                //标记为待隐藏
                panelInfo.isHide = true;
                //委托函数置空 因为要隐藏了回调函数不会调用了
                panelInfo.callback = null;
            }
            else//已经加载结束
            {
                panelInfo.panel.HideMe();
                if (isDestory)
                {
                    GameObject.Destroy(panelInfo.panel.gameObject);
                    panelDic.Remove(panelName);
                }
                else
                {
                    panelInfo.panel.gameObject.SetActive(false);
                }
            }
        }
        
        /// <summary>
        /// 获取面板
        /// </summary>
        /// <param name="callback">回调函数</param>
        /// <typeparam name="T">面板类型</typeparam>
        public void GetPanel<T>(UnityAction<T> callback) where T : BasePanel
        {
            var panelName = typeof(T).Name;
            if (panelDic.TryGetValue(panelName, out var rawInfo))
            {
                //取出字典中已经占好位置的数据
                var panelInfo = rawInfo as PanelInfo<T>;
                if (panelInfo == null)
                {
                    Debug.LogError($"[UIMgr] 面板信息类型转换失败：{panelName}，请检查字典数据类型");
                    return;
                }
                //正在加载中
                if (panelInfo.panel == null)//加载中 应该等待加载结束 再通过回调传递给外部去使用
                {
                    panelInfo.callback += callback;
                }
                else if (!panelInfo.isHide)//加载结束 并且没有隐藏
                {
                    callback?.Invoke(panelInfo.panel);
                }
            }
        }

        /// <summary>
        /// 为控件添加自定义事件
        /// </summary>
        /// <param name="control">对应的控件</param>
        /// <param name="type">事件的类型</param>
        /// <param name="callback">响应的函数</param>
        public static void AddCustomEventListener(UIBehaviour control, EventTriggerType type,
            UnityAction<BaseEventData> callback)
        {
            //这种逻辑主要是用于保证 控件上只会挂载一个EventTrigger
            var trigger = control.GetComponent<EventTrigger>();
            if (trigger == null)
            {
                trigger = control.gameObject.AddComponent<EventTrigger>();
            }

            var entry = new EventTrigger.Entry();
            entry.eventID = type;
            entry.callback.AddListener(callback);
            
            trigger.triggers.Add(entry);
        }
     
        /// <summary>
        /// 主要用于里式替换原则 在字典中 用父类容器装载子类对象
        /// </summary>
        private abstract class BasePanelInfo
        {
            
        }
        
        /// <summary>
        /// 用于存储面板信息 和加载完成的回调函数的
        /// </summary>
        /// <typeparam name="T">面板的类型</typeparam>
        private class PanelInfo<T> : BasePanelInfo where T : BasePanel
        {
            public T panel;
            public UnityAction<T> callback;
            public bool isHide;

            public PanelInfo(UnityAction<T> callback)
            {
                this.callback += callback;
            }
        }
    }
}