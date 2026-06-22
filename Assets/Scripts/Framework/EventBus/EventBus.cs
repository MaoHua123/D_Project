using System.Collections.Generic;
using Framework.EventBus;
using UnityEngine.Events;
using UnityEngine.Windows.Speech;

namespace D_Project.Framework
{
    /// <summary>
    /// 用于 里式替换原则 装载子类的父类
    /// </summary>
    public abstract class EventInfoBase
    {
        
    }

    /// <summary>
    /// 用来包裹 对应观察者 函数委托的 类
    /// </summary>
    /// <typeparam name="T"></typeparam>
    public class EventInfo<T> : EventInfoBase
    {
        /// <summary>
        /// 真正观察者 对应的 函数信息 记录在其中
        /// </summary>
        public UnityAction<T> actions;

        public EventInfo(UnityAction<T> action)
        {
            actions += action;
        }
    }

    /// <summary>
    /// 主要用来记录无参无返回值委托
    /// </summary>
    public class EventInfo : EventInfoBase
    {
        public UnityAction actions;

        public EventInfo(UnityAction action)
        {
            actions += action;
        }
    }
    
    /// <summary>
    /// 事件总线模块
    /// </summary>
    public class EventBus : BaseManager<EventBus>
    {
        /// <summary>
        /// 用于记录对应事件 关联的 对应的逻辑
        /// </summary>
        private readonly Dictionary<E_EventType, EventInfoBase> eventDic = new();

        private EventBus()
        {
            
        }

        /// <summary>
        /// 触发事件 含参
        /// </summary>
        /// <param name="eventName">事件名字</param>
        /// <param name="info">传入的参数</param>
        /// <typeparam name="T">参数类型</typeparam>
        public void EventTrigger<T>(E_EventType eventName, T info)
        {
            if (eventDic.TryGetValue(eventName, out var rawInfo))
            {
                if (rawInfo is EventInfo<T> eventInfo)
                {
                    eventInfo.actions?.Invoke(info);
                }
            }
        }
        
        /// <summary>
        /// 触发事件 无参
        /// </summary>
        /// <param name="eventName">事件名字</param>
        public void EventTrigger(E_EventType eventName)
        {
            if (eventDic.TryGetValue(eventName, out var rawInfo))
            {
                if (rawInfo is EventInfo eventInfo)
                {
                    eventInfo.actions?.Invoke();
                }
            }
        }

        /// <summary>
        /// 添加事件监听者 含参
        /// </summary>
        /// <param name="eventName">事件名字</param>
        /// <param name="func">触发后的回调函数</param>
        /// <typeparam name="T">参数类型</typeparam>
        public void AddEventListener<T>(E_EventType eventName, UnityAction<T> func)
        {
            if (eventDic.TryGetValue(eventName, out var rawInfo))
            {
                if (rawInfo is EventInfo<T> eventInfo)
                {
                    eventInfo.actions += func;
                }
            }
            else
            {
                eventDic.Add(eventName, new EventInfo<T>(func));
            }
        }

        /// <summary>
        /// 添加事件监听者 无参
        /// </summary>
        /// <param name="eventName">事件名字</param>
        /// <param name="func">触发后的回调函数</param>
        public void AddEventListener(E_EventType eventName, UnityAction func)
        {
            if (eventDic.TryGetValue(eventName, out var rawInfo))
            {
                if (rawInfo is EventInfo eventInfo)
                {
                    eventInfo.actions += func;
                }
            }
            else
            {
                eventDic.Add(eventName, new EventInfo(func));
            }
        }
        
        /// <summary>
        /// 移除事件监听者 含参
        /// </summary>
        /// <param name="eventName">事件名字</param>
        /// <param name="func">移除的回调函数（须与添加监听者时传入的函数一致）</param>
        /// <typeparam name="T">参数类型</typeparam>
        public void RemoveEventListener<T>(E_EventType eventName, UnityAction<T> func)
        {
            if (eventDic.TryGetValue(eventName, out var rawInfo))
            {
                if (rawInfo is EventInfo<T> eventInfo)
                {
                    eventInfo.actions -= func;
                }
            }
        }
        
        /// <summary>
        /// 移除事件监听者 无参
        /// </summary>
        /// <param name="eventName">事件名字</param>
        /// <param name="func">移除的回调函数（须与添加监听者时传入的函数一致）</param>
        public void RemoveEventListener(E_EventType eventName, UnityAction func)
        {
            if (eventDic.TryGetValue(eventName, out var rawInfo))
            {
                if (rawInfo is EventInfo eventInfo)
                {
                    eventInfo.actions -= func;
                }
            }
        }

        /// <summary>
        /// 清空所有事件的监听
        /// </summary>
        public void Clear()
        {
            eventDic.Clear();
        }

        /// <summary>
        /// 清除指定某一个事件的所有监听
        /// </summary>
        /// <param name="eventName">事件名字</param>
        public void Clear(E_EventType eventName)
        {
            eventDic.Remove(eventName);
        }
    }
}