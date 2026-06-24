using System.Collections;
using D_Project.Framework;
using UnityEngine;

namespace D_Project.EntityFX
{
    /// <summary>
    /// 闪色效果
    /// </summary>
    public class HitFlash : BaseManager<HitFlash>
    {
        private HitFlash()
        {
            
        }
        

        /// <summary>
        /// 闪光效果
        /// </summary>
        /// <param name="obj">目标物体</param>
        /// <param name="color">闪光颜色</param>
        /// <param name="duration">持续时间</param>
        public void FlashColor(GameObject obj, Color color, float duration)
        {
            MonoManager.Instance.StartCoroutine(FlashCoroutine(obj, color, duration));
        }

        private IEnumerator FlashCoroutine(GameObject obj, Color targetColor, float duriation)
        {
            SpriteRenderer spriteRender = obj.GetComponentInChildren<SpriteRenderer>();
            if (spriteRender == null)
            {
                yield break;
            }
            
            Color originalColor = spriteRender.color;
            spriteRender.color = targetColor;
            yield return new WaitForSeconds(duriation);

            //若对象已经被回收 则不恢复颜色 在对应的OnEnable里重置颜色
            if (obj == null || !obj.activeInHierarchy)
            {
                yield break;
            }
            
            spriteRender.color = originalColor;
            
        }
    }
}