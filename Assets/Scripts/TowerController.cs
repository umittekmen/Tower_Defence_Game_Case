using UnityEngine;

public class TowerController : MonoBehaviour
{
    [Header("Tower Settings")]
    public float range = 20f; // Menzil artırıldı
    public float damage = 25f; // Hasar dengelendi
    public float attackSpeed = 5f; // Saniyede 5 saldırı (hızlı)
    public int cost = 50;
    
    [Header("Targeting")]
    public Transform target;
    public LayerMask enemyLayer = 1; // Default layer
    
    [Header("Visual")]
    public GameObject turretHead; // Tower'ın dönen kısmı
    public GameObject bulletPrefab; // Mermi prefab'ı
    public GameObject firePoint; // Mermi çıkış noktası
    
    private float lastAttackTime;
    private bool hasTarget = false;
    
    void Start()
    {
        // Turret head'i otomatik bul
        if (turretHead == null)
        {
            turretHead = gameObject;
        }
        
        // Fire point'i otomatik bul
        if (firePoint == null)
        {
            firePoint = gameObject;
        }
        
        // Target'i otomatik bul (başlangıçta boş kalabilir)
        target = null;
    }
    
    void Update()
    {
        // Hedef ara
        FindTarget();
        
        // Hedef varsa saldır
        if (hasTarget && target != null)
        {
            // Tower'ı hedefe çevir
            RotateToTarget();
            
            // Attack time check
            float timeSinceLastAttack = Time.time - lastAttackTime;
            float attackInterval = 1f / attackSpeed;
            
            // Saldır
            if (timeSinceLastAttack >= attackInterval)
            {
                Attack();
                lastAttackTime = Time.time;
            }
        }
        else
        {
            Debug.Log("Tower has no target");
        }
    }
    
    void FindTarget()
    {
        // Menzil içindeki düşmanları bul (2D)
        Collider2D[] enemies = Physics2D.OverlapCircleAll(transform.position, range, enemyLayer);
        
        if (enemies.Length > 0)
        {
            // En yakın düşmanı hedefle
            float closestDistance = Mathf.Infinity;
            Transform closestEnemy = null;
            
            foreach (Collider2D enemy in enemies)
            {
                EnemyController enemyController = enemy.GetComponent<EnemyController>();
                if (enemyController != null) // Sadece EnemyController'ı olan objeleri hedefle
                {
                    float distance = Vector3.Distance(transform.position, enemy.transform.position);
                    if (distance < closestDistance)
                    {
                        closestDistance = distance;
                        closestEnemy = enemy.transform;
                    }
                }
            }
            
            target = closestEnemy;
            hasTarget = true;
            
            // Target found - debug removed for cleaner console
        }
        else
        {
            target = null;
            hasTarget = false;
        }
    }
    
    void RotateToTarget()
    {
        if (target != null && turretHead != null)
        {
            Vector3 direction = target.position - turretHead.transform.position;
            direction.y = 0; // Sadece yatay döndürme
            
            if (direction != Vector3.zero)
            {
                Quaternion targetRotation = Quaternion.LookRotation(direction);
                turretHead.transform.rotation = Quaternion.Slerp(turretHead.transform.rotation, targetRotation, Time.deltaTime * 5f);
            }
        }
    }
    
    void Attack()
    {
        // Attack called - debug removed
        
        if (target != null && bulletPrefab != null && firePoint != null)
        {
            // Mermi oluştur
            GameObject bullet = Instantiate(bulletPrefab, firePoint.transform.position, firePoint.transform.rotation);
            
            // Mermi script'ini al ve hedefi ata
            BulletController bulletScript = bullet.GetComponent<BulletController>();
            if (bulletScript != null)
            {
                bulletScript.SetTarget(target, damage);
                // Bullet created and target set
            }
            else
            {
                Debug.LogError("BulletController not found on bullet prefab!");
            }
            
            Debug.Log($"Tower attacked! Damage: {damage}");
        }
        else
        {
            Debug.LogError($"Attack failed! Target: {target != null}, BulletPrefab: {bulletPrefab != null}, FirePoint: {firePoint != null}");
        }
    }
    
    // Tower'ı geliştirme
    public void Upgrade()
    {
        damage *= 1.5f;
        range *= 1.2f;
        attackSpeed *= 1.3f;
        
        Debug.Log($"Tower upgraded! New damage: {damage}");
    }
    
    // Menzili görsel olarak göster (debug için)
    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, range);
    }
}
