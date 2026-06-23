using D_Project.Framework;
using D_Project.SOScripts;
using UnityEngine;

namespace D_Project.Item
{
    public class Bullet : MonoBehaviour
    {
        [Header("子弹射出多长时间后回收")]
        public float autoRecycleTime = 2f;

        private Vector2 flyDir;
        private float recycleTimer;
        private Rigidbody2D rb;

        public BulletData bulletData;

        private void Awake()
        {
            rb = GetComponent<Rigidbody2D>();
        }

        private void OnEnable()
        {
            //每次激活时重置计时器
            recycleTimer = autoRecycleTime;
        }

        private void Update()
        {
            rb.velocity = flyDir * bulletData.moveSpeed;
        
            //超时自动回收
            recycleTimer -= Time.deltaTime;
            if (recycleTimer <= 0)
            {
                PoolManager.Instance.PushObj(gameObject);
            }
        }
    
        /// <summary>
        /// 设置子弹飞行方向并转向目标方向
        /// </summary>
        /// <param name="dir">目标飞行方向</param>
        public void SetFlyDir(Vector2 dir)
        {
            flyDir = dir.normalized;

            float angle = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg - 90;
            transform.rotation = Quaternion.Euler(0, 0, angle);
        }
    
        //碰撞后回收
        private void OnTriggerEnter2D(Collider2D other)
        {
            if (other.CompareTag("Enemy") && other.TryGetComponent(out Enemy enemy))
            {
                enemy.TakeDamage(bulletData.attackDamage);
            }
            else if (other.CompareTag("Player"))
            {
                return;
            }
            PoolManager.Instance.PushObj(gameObject);
        }
    }
}