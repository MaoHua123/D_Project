using UnityEngine;

namespace D_Project.Framework
{
    /// <summary>
    /// 该脚本用于挂载到需要使用缓存池功能的预设体对象上
    /// 场景上最多可同时出现maxNum个此物体
    /// </summary>
    public class PoolObj : MonoBehaviour
    {
        public int maxNum;
    }
}