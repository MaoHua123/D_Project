using System;
using D_Project.Framework;
using D_Project.Item;
using UnityEngine;
using D_Project.Panels;
using D_Project.EntityFX;
using D_Project.GM;

namespace D_Project.Player
{
    public class PlayerController : MonoBehaviour
{
    [Header("玩家移动速度")]
    public float playerMoveSpeed = 5;
    [Header("子弹射出的位置（场景拖入）")]
    public Transform bulletShootPos;
    [Header("Bullet资源路径")]
    public string bulletResPath = "Prefabs/Bullet";
    
    [Header("初始血量")]
    public int maxHp = 100;
    [Header("受伤后无敌时长")]
    public float hurtCd = 1f;

    [SerializeField]
    private int currentHp;
    private float hurtTimer;

    public int CurrentHp => currentHp;

    private Rigidbody2D rb;
    private Camera mainCamera;
    
    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        mainCamera = Camera.main;

        var gameManager = GameManager.Instance;
        Debug.Log("GameManager预加载完成");
    }

    private void OnEnable()
    {
        SpriteRenderer spriteRenderer = GetComponentInChildren<SpriteRenderer>();
        if (spriteRenderer != null)
        {
            spriteRenderer.color = Color.white;
        }
    }

    private void Start()
    {
        currentHp = maxHp;
        UpdateUI();
    }

    private void Update()
    {
        if (GameEntry.IsPauseGame)
        {
            return;
        }
        
        float x = Input.GetAxisRaw("Horizontal");
        float y = Input.GetAxisRaw("Vertical");
        Vector2 moveDir = new Vector2(x, y).normalized;
        rb.velocity = moveDir * playerMoveSpeed;

        if (hurtTimer > 0)
        {
            hurtTimer -= Time.deltaTime;
        }

        if (Input.GetMouseButtonDown(0))
        {
            ShootBullet();
        }
    }

    /// <summary>
    /// 玩家受伤
    /// </summary>
    /// <param name="damage">受到的伤害</param>
    public void TakeDamage(int damage)
    {
        if (hurtTimer > 0 || currentHp <= 0)
        {
            return;
        }
    
        currentHp -= damage;
        HitFlash.Instance.FlashColor(gameObject, Color.green, 0.1f);
        hurtTimer = hurtCd;
        UpdateUI();
    
        if (currentHp <= 0)
        {
            PlayerDie();
        }
    }

    private void UpdateUI()
    {
        EventBus.Instance.EventTrigger(E_EventType.E_PlayerHpChange, this);
    }
    
    private void PlayerDie()
    {
        Time.timeScale = 0;
        
        SceneLoadManager.Instance.LoadSceneAsync("EndScene", null);
        UIManager.Instance.ShowPanel<EndPanel>(E_UILayer.Top);
        MusicManager.Instance.StopBGM();
        MusicManager.Instance.PlayBGM("BeginAndEndBGM");
    }

    private void ShootBullet()
    {
        Vector2 mouseScreenPos = Input.mousePosition;
        Vector2 mouseWorldPos = mainCamera.ScreenToWorldPoint(mouseScreenPos);
        Vector2 playerPos = transform.position;
        
        Vector2 shootDir = mouseWorldPos - playerPos;
        shootDir.Normalize();
        
        //玩家转向目标方向
        float playerAngle = Mathf.Atan2(shootDir.y, shootDir.x) * Mathf.Rad2Deg - 90;
        transform.rotation = Quaternion.Euler(0, 0, playerAngle);

        //从缓存池里取出子弹
        GameObject bulletObj = PoolManager.Instance.GetObj(bulletResPath);
        if (bulletObj == null)
        {
            return;
        }
        
        //设置子弹生成位置
        bulletObj.transform.position = bulletShootPos.position;

        //给子弹设置飞行方向
        Bullet bullet = bulletObj.GetComponent<Bullet>();
        if (bullet != null)
        {
            bullet.SetFlyDir(shootDir);
        }

        MusicManager.Instance.PlaySound("Shoot");
    }
}
}