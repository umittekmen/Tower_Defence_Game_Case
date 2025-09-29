using UnityEngine;

public class BulletController : MonoBehaviour
{
    [Header("Bullet Settings")]
    public float speed = 20f;
    public float lifetime = 2f; // 2 saniye sonra yok ol
    
    [Header("Target Settings")]
    public Transform target;
    public float damage = 25f; // Bullet hasarı
    public float range = 10f; // Tower menzili
    
    [Header("Shoot Direction")]
    public Vector3 shootDirection = Vector3.forward; // Karakterin baktığı yön
    
    void Start()
    {
        Debug.Log($"🎯 Bullet spawn edildi! Pozisyon: {transform.position}");
        
        // Eğer target yoksa otomatik bul
        if (target == null)
        {
            Debug.Log("🔍 Bullet target bulamadı, otomatik arıyor...");
            FindNearestEnemy();
        }
        else
        {
            Debug.Log($"✅ Bullet target buldu: {target.name}");
        }
        
        // Belirli süre sonra yok ol
        Destroy(gameObject, lifetime);
    }
    
    void Update()
    {
        // Target varsa hedefe doğru hareket et
        if (target != null)
        {
            Vector3 direction = (target.position - transform.position).normalized;
            transform.position += direction * speed * Time.deltaTime;
            
            // Hedefe çok yaklaştıysa vur
            if (Vector3.Distance(transform.position, target.position) < 0.5f)
            {
                HitTarget();
            }
        }
        else
        {
            // Target yoksa shootDirection'a doğru hareket et
            transform.position += shootDirection * speed * Time.deltaTime;
        }
    }
    
    public void SetTarget(Transform newTarget, float newDamage)
    {
        target = newTarget;
        damage = newDamage;
        
        Debug.Log($"🎯 Bullet target atandı: {(target != null ? target.name : "NULL")}, Hasar: {damage}");
        
        // Hedefe doğru dön
        if (target != null)
        {
            Vector3 direction = (target.position - transform.position).normalized;
            transform.rotation = Quaternion.LookRotation(direction);
            Debug.Log($"🧭 Bullet yönü ayarlandı: {direction}");
        }
    }
    
    void HitTarget()
    {
        Debug.Log($"💥 Bullet hedefe çarptı! Target: {(target != null ? target.name : "NULL")}");
        
        // Hedefe hasar ver
        if (target != null)
        {
            EnemyController enemy = target.GetComponent<EnemyController>();
            if (enemy != null)
            {
                Debug.Log($"🎯 Bullet düşmana vurdu! Düşman: {enemy.name}, Hasar: {damage}");
                enemy.TakeDamage((int)damage);
                Debug.Log($"💀 Düşman {damage} hasar aldı! Kalan can: {enemy.health}");
            }
            else
            {
                Debug.LogWarning("❌ Target'ta EnemyController bulunamadı!");
            }
        }
        else
        {
            Debug.LogWarning("❌ Target null!");
        }
        
        // Mermiyi yok et
        Debug.Log("💨 Bullet yok ediliyor...");
        Destroy(gameObject);
    }
    
    // Mermi başka bir şeye çarparsa (2D)
    void OnTriggerEnter2D(Collider2D other)
    {
        Debug.Log($"🔍 Bullet 2D collision: {other.name}");
        
        // Kurşunların birbirine çarpmasını engelle
        if (other.name.Contains("bullet") || other.name.Contains("Kursun"))
        {
            Debug.Log("🚫 Bullet başka bullet'a çarptı, görmezden geliniyor");
            return; // Diğer kurşunlara çarpmayı görmezden gel
        }
        
        // Warrior'a çarpmayı engelle
        if (other.name.Contains("Worrior") || other.name.Contains("Warrior") || other.name.Contains("FantasyArcher"))
        {
            Debug.Log("🚫 Bullet warrior'a çarptı, görmezden geliniyor");
            return; // Warrior'a çarpmayı görmezden gel
        }
        
        EnemyController enemy = other.GetComponent<EnemyController>();
        if (enemy != null)
        {
            Debug.Log($"✅ Bullet düşmanla çarpıştı: {enemy.name}");
            HitTarget();
        }
        else
        {
            Debug.Log($"❌ Bullet düşman olmayan objeye çarptı: {other.name}");
        }
    }
    
    // 3D collision için de ekleyelim (yedek)
    void OnTriggerEnter(Collider other)
    {
        Debug.Log($"🔍 Bullet 3D collision: {other.name}");
        
        // Kurşunların birbirine çarpmasını engelle
        if (other.name.Contains("bullet") || other.name.Contains("Kursun"))
        {
            Debug.Log("🚫 Bullet başka bullet'a çarptı (3D), görmezden geliniyor");
            return; // Diğer kurşunlara çarpmayı görmezden gel
        }
        
        // Warrior'a çarpmayı engelle
        if (other.name.Contains("Worrior") || other.name.Contains("Warrior") || other.name.Contains("FantasyArcher"))
        {
            Debug.Log("🚫 Bullet warrior'a çarptı (3D), görmezden geliniyor");
            return; // Warrior'a çarpmayı görmezden gel
        }
        
        EnemyController enemy = other.GetComponent<EnemyController>();
        if (enemy != null)
        {
            Debug.Log($"✅ Bullet düşmanla çarpıştı (3D): {enemy.name}");
            HitTarget();
        }
        else
        {
            Debug.Log($"❌ Bullet düşman olmayan objeye çarptı (3D): {other.name}");
        }
    }
    
    void OnDestroy()
    {
        // BulletController artık kullanılmıyor - raycast sistemi aktif
    }
    
    // En yakın düşmanı bul
    void FindNearestEnemy()
    {
        Debug.Log($"🔍 Bullet menzildeki düşmanları arıyor... Menzil: {range}");
        
        // OverlapCircle ile menzildeki düşmanları bul
        Collider2D[] enemies = Physics2D.OverlapCircleAll(transform.position, range);
        
        Debug.Log($"📊 Bullet {enemies.Length} obje buldu");
        
        Transform nearestEnemy = null;
        float nearestDistance = float.MaxValue;
        
        foreach (Collider2D col in enemies)
        {
            EnemyController enemy = col.GetComponent<EnemyController>();
            if (enemy != null)
            {
                float distance = Vector3.Distance(transform.position, col.transform.position);
                Debug.Log($"🎯 Düşman bulundu: {enemy.name}, Mesafe: {distance:F2}");
                
                if (distance < nearestDistance)
                {
                    nearestDistance = distance;
                    nearestEnemy = col.transform;
                }
            }
            else
            {
                Debug.Log($"❌ EnemyController bulunamadı: {col.name}");
            }
        }
        
        if (nearestEnemy != null)
        {
            target = nearestEnemy;
            Debug.Log($"✅ Bullet otomatik hedef buldu: {nearestEnemy.name}, Mesafe: {nearestDistance:F2}");
        }
        else
        {
            Debug.LogWarning("❌ Bullet menzilde düşman bulamadı!");
        }
    }
}
