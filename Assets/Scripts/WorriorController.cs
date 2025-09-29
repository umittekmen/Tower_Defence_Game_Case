using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections;
using System.Collections.Generic;
public class WorriorController : MonoBehaviour
{
    const float moveSpeed = 15f;
    Rigidbody2D rb;
    InputAction moveAction;
    InputAction attack;
    InputAction mousePosition;
    public LayerMask enemyLayer = -1; // Tüm layer'lar (test için)
    
    // Raycast sistemi
    [Header("Raycast System")]
    public int damage = 50; // Hasar miktarı artırıldı
    public float range = 200f; // Menzil artırıldı
    
    // Animasyon bileşenleri
    Animator animator;
    bool isMoving = false;
    bool isAttacking = false;
    bool isDead = false;
    
    // I-Frame sistemi
    [Header("I-Frame System")]
    public bool isInvincible = false;
    public float invincibilityDuration = 1f; // I-frame süresi
    public float flashInterval = 0.1f; // Yanıp sönme hızı
    private SpriteRenderer spriteRenderer;
    private Color originalColor;
    
    // Health sistemi
    [Header("Health System")]
    public int maxHealth = 100;
    public int currentHealth = 100;
    
    // Billboard için kamera referansı
    Camera mainCamera;
    
    // Hareket yönü için
    Vector3 lastMovementDirection = Vector3.forward;


    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
        mainCamera = Camera.main;
        
        // SpriteRenderer'ı bul (I-frame için)
        spriteRenderer = GetComponent<SpriteRenderer>();
        if (spriteRenderer != null)
        {
            originalColor = spriteRenderer.color;
        }
        
        // Animator kontrolü (isteğe bağlı)
        if (animator == null)
        {
            Debug.LogWarning("Animator component bulunamadı! Animasyonlar çalışmayacak.");
        }
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        // EkranHesaplayici'yi başlat
        EkranHesaplayici.Init();
        
        // Rigidbody2D ayarları
        rb.gravityScale = 0f; // Gravity kapalı
        rb.linearDamping = 0f; // Hava direnci yok
        rb.angularDamping = 0f; // Dönme direnci yok
        
        // WASD için ayrı ayrı tuşlar
        moveAction = new InputAction("Move", InputActionType.Value);
        moveAction.AddCompositeBinding("2DVector")
            .With("Up", "<Keyboard>/w")
            .With("Down", "<Keyboard>/s")
            .With("Left", "<Keyboard>/a")
            .With("Right", "<Keyboard>/d");
            
        attack = new InputAction("Attack", InputActionType.Button, "<Mouse>/leftButton");
        mousePosition = new InputAction("MousePosition", InputActionType.Value, "<Mouse>/position");
        
        moveAction.Enable();
        attack.Enable();
        mousePosition.Enable();
        
        // Karakter boyutunu büyüt ve sabit tut
        transform.localScale = new Vector3(4f, 4f, 4f); // Çok büyük boyut (4,4,4)
    }

    // Update is called once per frame
    void Update()
    {
        if (attack.triggered)
        {
            Attack();
        }
        
        // Billboard sistemi (boyut sabit kalacak)
        UpdateBillboard();
    }
    void FixedUpdate()
    {
        Vector2 moveVector = moveAction.ReadValue<Vector2>();
        
        // Hareket için MovePosition kullan (3D hareket)
        if (moveVector.magnitude > 0.1f)
        {
            // 2D input'u 3D'ye çevir (X ve Z ekseni)
            Vector3 moveVector3D = new Vector3(moveVector.x, 0f, moveVector.y);
            Vector3 newPosition = transform.position + moveVector3D * moveSpeed * Time.fixedDeltaTime;
            
            // Transform.position kullan (Rigidbody2D yerine)
            transform.position = newPosition;
        }
        else
        {
            // Hareket yoksa velocity'yi sıfırla
            rb.linearVelocity = Vector2.zero;
        }
        
        // Hareket animasyonu kontrolü
        bool wasMoving = isMoving;
        isMoving = moveVector.magnitude > 0.1f;
        
        if (isMoving != wasMoving && animator != null)
        {
            animator.SetBool("isMoving", isMoving);
        }
    }
    
    void Attack()
    {
        if (!isAttacking && !isDead)
        {
            isAttacking = true;
            if (animator != null)
            {
                animator.SetTrigger("isAttack");
            }
            
            // Raycast ile düşmana vur
            ShootRaycast();
            
            // Saldırı animasyonu bittiğinde isAttacking'i false yap
            Invoke("ResetAttack", 0.5f);
        }
    }
    
    void AttackEnemies()
    {
        // Warrior'ın etrafındaki düşmanları bul (2D) - sadece enemy layer
        float attackRange = 50f; // Warrior menzili (büyük map için)
        int attackDamage = 75; // Warrior'ın hasarı (güçlü yakın dövüş)
        
        Debug.Log($"=== WARRIOR ATTACK DEBUG ===");
        Debug.Log($"Warrior pozisyonu: {transform.position}");
        Debug.Log($"Attack range: {attackRange}");
        
        // Geçici: Tüm layer'ları kontrol et (debug için)
        Collider2D[] enemies = Physics2D.OverlapCircleAll(transform.position, attackRange);
        
        Debug.Log($"Warrior attack! Found {enemies.Length} objects in range {attackRange}");
        
        int enemiesAttacked = 0;
        foreach (Collider2D enemy in enemies)
        {
            // Warrior'ın kendisini hariç tut
            if (enemy.gameObject == gameObject)
            {
                Debug.Log($"Skipping self: {enemy.name}");
                continue;
            }
            
            Debug.Log($"Checking object: {enemy.name} (Layer: {enemy.gameObject.layer})");
            Debug.Log($"Object pozisyonu: {enemy.transform.position}");
            Debug.Log($"Distance to warrior: {Vector3.Distance(transform.position, enemy.transform.position)}");
            
            EnemyController enemyController = enemy.GetComponent<EnemyController>();
            if (enemyController != null)
            {
                // Düşmana hasar ver
                enemyController.TakeDamage(attackDamage);
                enemiesAttacked++;
                Debug.Log($"✅ Warrior attacked enemy! Damage: {attackDamage}");
            }
            else
            {
                Debug.LogWarning($"❌ Object {enemy.name} has no EnemyController component!");
            }
        }
        
        Debug.Log($"Total enemies attacked: {enemiesAttacked}");
        
        // Eğer hiç enemy bulunamadıysa, tüm objeleri kontrol et (debug için)
        if (enemies.Length == 0)
        {
            Collider2D[] allObjects = Physics2D.OverlapCircleAll(transform.position, attackRange);
            Debug.Log($"No objects found in range! Checking smaller range...");
            
            // Daha küçük menzil dene
            Collider2D[] closeObjects = Physics2D.OverlapCircleAll(transform.position, 1f);
            Debug.Log($"Found {closeObjects.Length} objects in 1 unit range:");
            foreach (Collider2D obj in closeObjects)
            {
                Debug.Log($"- {obj.name} (Layer: {obj.gameObject.layer}) at {obj.transform.position}");
            }
        }
    }
    
    void ShootRaycast()
    {
        // Mouse pozisyonunu al (New Input System)
        Vector2 mousePos2D = mousePosition.ReadValue<Vector2>();
        
        // Warrior pozisyonu
        Vector3 warriorPos = transform.position;
        
        // Mouse pozisyonunu world koordinatlarına çevir
        Vector3 mouseWorldPos = Camera.main.ScreenToWorldPoint(new Vector3(mousePos2D.x, mousePos2D.y, 10f));
        
        // Raycast yönü hesapla (2D için X ve Z ekseni)
        Vector2 direction = new Vector2(
            mouseWorldPos.x - warriorPos.x,
            mouseWorldPos.z - warriorPos.z
        ).normalized;
        
        // Alternatif: OverlapCircle ile düşmanları bul
        Collider2D[] enemies = Physics2D.OverlapCircleAll(warriorPos, range);
        
        // En yakın düşmanı bul
        EnemyController nearestEnemy = null;
        float nearestDistance = float.MaxValue;
        
        foreach (Collider2D col in enemies)
        {
            if (col.gameObject == gameObject) continue; // Kendini atla
            
            EnemyController enemy = col.GetComponent<EnemyController>();
            if (enemy != null)
            {
                float distance = Vector3.Distance(warriorPos, col.transform.position);
                if (distance < nearestDistance)
                {
                    nearestDistance = distance;
                    nearestEnemy = enemy;
                }
            }
        }
        
        if (nearestEnemy != null)
        {
            nearestEnemy.TakeDamage(damage);
        }
        
        // Debug için raycast çizgisi
        Debug.DrawRay(warriorPos, new Vector3(direction.x, 0f, direction.y) * range, Color.red, 0.1f);
    }
    
    GameObject FindNearestEnemy()
    {
        // Warrior'ın etrafındaki düşmanları bul
        Collider2D[] enemies = Physics2D.OverlapCircleAll(transform.position, 100f);
        
        GameObject nearestEnemy = null;
        float nearestDistance = float.MaxValue;
        
        foreach (Collider2D enemy in enemies)
        {
            if (enemy.gameObject == gameObject) continue;
            
            EnemyController enemyController = enemy.GetComponent<EnemyController>();
            if (enemyController != null)
            {
                float distance = Vector3.Distance(transform.position, enemy.transform.position);
                if (distance < nearestDistance)
                {
                    nearestDistance = distance;
                    nearestEnemy = enemy.gameObject;
                }
            }
        }
        
        Debug.Log($"En yakın enemy: {(nearestEnemy != null ? nearestEnemy.name : "Yok")}, Mesafe: {nearestDistance}");
        return nearestEnemy;
    }
    
    // Kurşun sistemi kaldırıldı - raycast sistemi kullanılıyor
    
    void ResetAttack()
    {
        isAttacking = false;
    }
    
    // Billboard sistemi - karakteri kamera yönüne çevir (boyut sabit)
    void UpdateBillboard()
    {
        if (mainCamera != null)
        {
            // Karakteri kamera yönüne çevir
            Vector3 direction = mainCamera.transform.position - transform.position;
            direction.y = 0; // Y eksenini sıfırla (sadece yatay döndürme)
            
            if (direction != Vector3.zero)
            {
                transform.rotation = Quaternion.LookRotation(direction);
            }
            
            // Boyutu sabit tut (billboard boyut değiştirmesin)
            transform.localScale = new Vector3(1f, 1f, 1f);
        }
    }
    
    // Billboard efekti - karakteri kamera yönüne çevir (alternatif)
    void BillboardToCamera()
    {
        if (mainCamera != null)
        {
            // TD oyunları için: karakteri kamera yönüne çevir
            Vector3 direction = mainCamera.transform.position - transform.position;
            direction.y = 0; // Y eksenini sıfırla (sadece yatay döndürme)
            
            if (direction != Vector3.zero)
            {
                // Billboard yönü hesaplandı
                
                // Karakteri kamera yönüne çevir
                transform.rotation = Quaternion.LookRotation(direction);
            }
        }
    }
    
    // Ölüm fonksiyonu - başka scriptlerden çağrılabilir
    public void Die()
    {
        if (!isDead)
        {
            isDead = true;
            if (animator != null)
            {
                animator.SetTrigger("Die");
            }
            Debug.Log("Character Died");
            
            // Ölüm sonrası hareket ve saldırıyı durdur
            rb.linearVelocity = Vector2.zero;
            moveAction.Disable();
            attack.Disable();
        }
    }
    
    // I-Frame sistemi metodları
    public void TakeDamage(int damageAmount)
    {
        if (isInvincible || isDead) return; // I-frame'de veya ölüyse hasar alma
        
        // Hasar al
        currentHealth -= damageAmount;
        Debug.Log($"Warrior {damageAmount} hasar aldı! Kalan can: {currentHealth}");
        
        // Can kontrolü
        if (currentHealth <= 0)
        {
            currentHealth = 0;
            Die();
        }
        
        // I-frame'e gir
        StartCoroutine(InvincibilityFrames());
    }
    
    IEnumerator InvincibilityFrames()
    {
        isInvincible = true;
        
        // Yanıp sönme efekti
        float elapsedTime = 0f;
        while (elapsedTime < invincibilityDuration)
        {
            if (spriteRenderer != null)
            {
                // Renk değiştir (şeffaflık)
                Color flashColor = originalColor;
                flashColor.a = 0.3f; // Şeffaf yap
                spriteRenderer.color = flashColor;
                
                yield return new WaitForSeconds(flashInterval);
                
                // Normal renge döndür
                spriteRenderer.color = originalColor;
                
                yield return new WaitForSeconds(flashInterval);
            }
            else
            {
                yield return new WaitForSeconds(flashInterval * 2);
            }
            
            elapsedTime += flashInterval * 2;
        }
        
        // I-frame bitir
        isInvincible = false;
        if (spriteRenderer != null)
        {
            spriteRenderer.color = originalColor;
        }
        
        Debug.Log("I-frame bitti!");
    }
    
    // Dirilme sonrası I-frame
    public void RespawnWithInvincibility()
    {
        if (isDead)
        {
            isDead = false;
            Debug.Log("Warrior dirildi!");
            
            // Dirilme sonrası I-frame
            StartCoroutine(InvincibilityFrames());
            
            // Kontrolleri tekrar aktifleştir
            moveAction.Enable();
            attack.Enable();
        }
    }
    
    // TemporarilyKinematic metodu kaldırıldı - raycast sistemi kullanılıyor
    
    void OnDestroy()
    {
        // Warrior yok oluyor
    }
}
