using UnityEngine;

namespace D_Project.SOScripts
{
    [CreateAssetMenu(fileName = "NewBulletData", menuName = "SO配置文件/BulletData")]
    public class BulletData :ScriptableObject
    {
        public int attackDamage;
        public float moveSpeed;
    }
}