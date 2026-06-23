namespace D_Project.Framework
{
    /// <summary>
    /// 事件类型 枚举
    /// </summary>
    public enum E_EventType
    {
        /// <summary>
        /// 场景切换时进度变化获取 —— 参数：float 0~1
        /// </summary>
        E_SceneLoadChange,
        
        /// <summary>
        /// 玩家血量变化 —— 参数：PlayerController本身
        /// </summary>
        E_PlayerHpChange,
        
        /// <summary>
        /// 显示对话节点
        /// </summary>
        E_ShowDialogue,
        
        /// <summary>
        /// 结束对话 ——无参数
        /// </summary>
        E_EndDialogue,
    }
}