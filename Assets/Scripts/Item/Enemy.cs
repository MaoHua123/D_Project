using D_Project.Player;
using D_Progect.SOScripts;
using D_Project.EntityFX;
using D_Project.Framework;
using UnityEngine;

namespace D_Project.Item
{
    public class Enemy : MonoBehaviour
{
    [Header("近战攻击距离")]
    public float attackRange = 0.7f;
    [Header("视野最大距离")]
    public float viewRange = 12f;
    [Header("离玩家过远的自动回收距离")]
    public float autoRecycleDis = 15f;
    
    [Header("攻击间隔")]
    public float attackCd = 0.8f;

    private int currentHp;

    private GameObject player;
    private float attackTimer;

    [Header("SO配置文件")]
    public EnemyData enemyData;

    //只检测玩家和障碍物
    private LayerMask mask;

    private void OnEnable()
    {
        CachePlayer();
        attackTimer = attackCd;

        currentHp = enemyData.maxHp;

        SpriteRenderer spriteRenderer = GetComponentInChildren<SpriteRenderer>();
        if (spriteRenderer != null)
        {
            spriteRenderer.color = enemyData.color;
        }
    }
    
    private void Start()
    {
        mask = LayerMask.GetMask("Player", "Obstacle");
        CachePlayer();
        currentHp = enemyData.maxHp;
    }

    private void Update()
    {
        if (player== null)
        {
            return;
        }

        Vector2 enemyPos = transform.position;
        Vector2 playerPos = player.transform.position;
        Vector2 dirToPlayer = playerPos - enemyPos;

        float sqrViewRange = viewRange * viewRange;
        float sqrDis = dirToPlayer.sqrMagnitude;
        float sqrAutoRecycleDis = autoRecycleDis * autoRecycleDis;

        if (sqrDis > sqrAutoRecycleDis)
        {
            PoolManager.Instance.PushObj(gameObject);
            return;
        }
        
        //射线视线检测
        bool canSeePlayer = false;
        if (sqrDis < sqrViewRange)
        {
            RaycastHit2D hit = Physics2D.Raycast(
                enemyPos,
                dirToPlayer.normalized,
                viewRange,
                mask
            );
            if (hit.collider != null && hit.collider.CompareTag("Player"))
            {
                canSeePlayer = true;
            }
        }

        if (canSeePlayer)
        {
            dirToPlayer.Normalize();
            float moveStep = enemyData.moveSpeed * Time.deltaTime;
            //朝玩家移动
            transform.Translate(dirToPlayer * moveStep,Space.World);

            float targetAngle = Mathf.Atan2(dirToPlayer.y, dirToPlayer.x) * Mathf.Rad2Deg - 90;
            transform.rotation = Quaternion.Euler(0, 0, targetAngle);
        }

        attackTimer -= Time.deltaTime;
        float sqrAttackRange = attackRange * attackRange;
        if (sqrDis < sqrAttackRange && attackTimer <= 0)
        {
            attackTimer = attackCd;
            var playerController = player.GetComponent<PlayerController>();
            if (playerController != null)
            {
                playerController.TakeDamage(enemyData.attackDamage);
            }
        }
    }

    public void TakeDamage(int damage)
    {
        if (currentHp <= 0)
        {
            return;
        }

        currentHp -= damage;
        HitFlash.Instance.FlashColor(gameObject, Color.white, 0.1f);
        if (currentHp <= 0)
        {
            EnemyDead();
        }
    }

    public void EnemyDead()
    {
        PoolManager.Instance.PushObj(gameObject);
    }

    private void CachePlayer()
    {
        if (player == null)
        {
            player = GameObject.FindWithTag("Player");
        }
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position,viewRange);
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position,attackRange);

        if (player != null)
        {
            Gizmos.color = Color.green;
            Gizmos.DrawLine(transform.position, player.transform.position);
        }
    }
}
}