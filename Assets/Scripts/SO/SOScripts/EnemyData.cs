using UnityEngine;

namespace D_Progect.SOScripts
{
    [CreateAssetMenu(fileName = "NewEnemyData", menuName = "SO配置文件/EnemyData")]
    public class EnemyData : ScriptableObject
    {
        public int maxHp;
        public int attackDamage;
        public float moveSpeed;
        public Color color = Color.red;
    }
}