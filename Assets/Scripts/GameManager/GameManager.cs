using D_Project.Framework;
using UnityEngine;
using Random = UnityEngine.Random;

namespace D_Project.GameManager
{
    public class GameManager : PersistentMonoSingleton<GameManager>
    {
        #region 自动生成Enemy相关

        [Header("Enemy资源路径")]
        public string enemyResPath = "Prefabs/Enemy";
        [Header("生成间隔")]
        public float spawnInterval = 0.5f;
        [Header("生成范围半径")]
        public float spawnRadius = 8f;

        private float spawnTimer;

        #endregion

        private Transform playerTransform;

        private void Start()
        {
            playerTransform = GameObject.FindWithTag("Player").transform;
        }

        private void Update()
        {
            spawnTimer -= Time.deltaTime;
            if (spawnTimer <= 0)
            {
                SpawnOneEnemy();
                spawnTimer = spawnInterval;
            }
        }

        private void SpawnOneEnemy()
        {
            GameObject playerObj = GameObject.FindWithTag("Player");
            if (playerObj == null)
            {
                playerTransform = null;
                return;
            }
            //更新缓存
            playerTransform = playerObj.transform;
        
            if (playerTransform == null)
            {
                return;
            }
        
            //在玩家生成范围半径边界上随机位置生成敌人
            Vector2 randomDir = Random.insideUnitCircle.normalized * spawnRadius;
            Vector2 spawnPos = (Vector2)playerTransform.position + randomDir;

            GameObject enemy = PoolManager.Instance.GetObj(enemyResPath);
            if (enemy == null)
            {
                return;
            }

            enemy.transform.position = spawnPos;
        }
    }
}