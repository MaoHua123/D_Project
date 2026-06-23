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
        [Header("闪白设置")]
        private Color flashWhite = Color.white;
        private float whiteDuration = 0.1f;

        [Header("闪红设置")]
        private Color flashRed = Color.red;
        private float redDuration = 0.1f;
        
        private Color flashGreen = Color.green;
        private float greenDuration = 0.1f;

        private HitFlash()
        {
            
        }

        /// <summary>
        /// 闪白效果
        /// </summary>
        /// <param name="obj">目标物体</param>
        public void FlashWhite(GameObject obj)
        {
            MonoManager.Instance.StartCoroutine(FlashCoroutine(obj, flashWhite, whiteDuration));
        }

        /// <summary>
        /// 闪红效果
        /// </summary>
        /// <param name="obj">目标物体</param>
        public void FlashRed(GameObject obj)
        {
            MonoManager.Instance.StartCoroutine(FlashCoroutine(obj, flashRed, redDuration));
        }

        /// <summary>
        /// 闪绿效果
        /// </summary>
        /// <param name="obj">目标物体</param>
        public void FlashGreen(GameObject obj)
        {
            MonoManager.Instance.StartCoroutine(FlashCoroutine(obj, flashGreen, greenDuration));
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