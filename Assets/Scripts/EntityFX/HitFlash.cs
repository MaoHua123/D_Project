using System.Collections;
using System.Collections.Generic;
using D_Project.Framework;
using UnityEngine;

namespace D_Project.EntityFX
{
    /// <summary>
    /// 闪色效果
    /// </summary>
    public class HitFlash : BaseManager<HitFlash>
    {
        //一个物体只允许同时存在一个闪光协程
        //Key:物体唯一InstanceID Value:这个物体正在跑的闪光协程
        private Dictionary<int, Coroutine> coroutines = new();
        
        private HitFlash()
        {
            
        }
        
        /// <summary>
        /// 闪光效果
        /// </summary>
        /// <param name="obj">目标物体</param>
        /// <param name="flashColor">闪光颜色</param>
        /// <param name="duration">持续时间</param>
        /// <param name="restoreColor">闪光后恢复的颜色（一般是物体默认颜色）</param>
        public void FlashColor(GameObject obj, Color flashColor, float duration, Color restoreColor)
        {
            int id = obj.GetInstanceID();
            
            //取消旧协程
            if (coroutines.TryGetValue(id, out var old))
            {
                if (old != null)
                {
                    MonoManager.Instance.StopCoroutine(old);
                    coroutines.Remove(id);
                }
            }
            
            Coroutine newCoroutine = MonoManager.Instance.StartCoroutine(FlashCoroutine(obj, flashColor, duration, restoreColor));

            coroutines[id] = newCoroutine;
        }

        private IEnumerator FlashCoroutine(GameObject obj, Color targetColor, float duration, Color restoreColor)
        {
            SpriteRenderer spriteRender = obj.GetComponentInChildren<SpriteRenderer>();
            if (spriteRender == null)
            {
                RemoveCoroutine(obj);
                yield break;
            }
            
            spriteRender.color = targetColor;
            yield return new WaitForSeconds(duration);

            if (spriteRender != null)
            {
                spriteRender.color = restoreColor;
            }
        }

        private void RemoveCoroutine(GameObject obj)
        {
            if (obj != null)
            {
                int id = obj.GetInstanceID();
                coroutines.Remove(id);
            }
        }
    }
}