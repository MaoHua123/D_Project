using UnityEngine;

namespace D_Progect.SO
{
    [CreateAssetMenu(fileName = "NewEnemyData", menuName = "SO配置文件/EnemyData")]
    public class EnemyData : ScriptableObject
    {
        public int maxHp;
        public int attackDamage;
        public float moveSpeed;
    }
}