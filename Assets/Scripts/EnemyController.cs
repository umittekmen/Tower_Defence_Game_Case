using UnityEngine;

public enum EnemyType
{
    Normal,    // Sarı - Orta hız, orta can, orta hasar
    Fast,      // Yeşil - Hızlı, az can, çok hasar
    Slow,      // Kırmızı - Yavaş, çok canlı, az hasar
    Speedy     // Mavi - Çok hızlı, az can, orta hasar
}

public class EnemyController : MonoBehaviour
{
    [Header("Enemy Settings")]
    public Transform[] targets;
    public float speed = 15f;
    public int health = 100;
    public int damage = 10;
    
    [Header("Animation")]
    public Animator animator;
    
    [Header("Attack Settings")]
    public float attackRange = 5f; // Saldırı menzili (artırıldı)
    public float attackCooldown = 2f; // Saldırı bekleme süresi
    private float lastAttackTime = 0f;
    private WorriorController warrior;
    
    [Header("Enemy Types")]
    public EnemyType enemyType = EnemyType.Normal;
    private SpriteRenderer spriteRenderer;
    
    [Header("Billboard System")]
    public bool useBillboard = false; // Boss için billboard efekti
    private Camera mainCamera;
    
    [Header("Prefabs")]
    [SerializeField] GameObject enemyPrefab; 
    [SerializeField] GameObject enemyPrefab2; // Boss prefab
    
    [Header("References")]
    private LevelKontroller levelKontroller;
    
    private int gecerliTargetIndex = 0;
    private bool hasReachedEnd = false;
    public bool isBoss = false;
    
    void Start()
    {
        // Animator'ı otomatik bul
        if (animator == null)
        {
            animator = GetComponent<Animator>();
        }
        
        // Level controller referansını otomatik bul
        levelKontroller = FindFirstObjectByType<LevelKontroller>();
        
        // Warrior'ı bul
        warrior = FindFirstObjectByType<WorriorController>();
        
        // SpriteRenderer'ı bul
        spriteRenderer = GetComponent<SpriteRenderer>();
        
        // Kamera referansını bul (billboard için)
        mainCamera = Camera.main;
        
        // Enemy tipine göre ayarları uygula
        ApplyEnemyTypeSettings();
        
        // Prefab'ı da güncelle (Editor'da)
        #if UNITY_EDITOR
        if (UnityEditor.PrefabUtility.IsPartOfPrefabInstance(gameObject))
        {
            UnityEditor.PrefabUtility.RecordPrefabInstancePropertyModifications(this);
        }
        #endif
        
        // Spawn point'i LevelController'dan al
        if (levelKontroller != null && levelKontroller.spawnPoint != null)
        {
            transform.position = levelKontroller.spawnPoint.transform.position;
        }
        
        
        // Enemy count'u artır
        if (levelKontroller != null)
        {
            levelKontroller.enemyCount++;
        }
        
        // Başlangıç animasyonu
        PlayAnimation("isMoving", true);
    }

    void Update()
    {
        MoveToTargets();
        
        // Warrior'a saldırı kontrolü - SADECE BASE'E GELDİĞİNDE
        if (warrior != null && hasReachedEnd) // hasReachedEnd kontrolü eklendi
        {
            CheckAndAttackWarrior();
        }
        
        // Billboard efekti (boss için)
        if (useBillboard && mainCamera != null)
        {
            UpdateBillboard();
        }
    }
    
    void MoveToTargets()
    {
        if (hasReachedEnd) return;
        
        // Warrior'a yakınsa saldırı moduna geç
        if (warrior != null)
        {
            float distanceToWarrior = Vector3.Distance(transform.position, warrior.transform.position);
            if (distanceToWarrior <= attackRange * 2f) // Saldırı menzilinin 2 katı
            {
                // Warrior'a doğru dön
                Vector3 directionToWarrior = (warrior.transform.position - transform.position).normalized;
                transform.rotation = Quaternion.LookRotation(directionToWarrior);
                return; // Waypoint takibini durdur
            }
        }
        
        if (gecerliTargetIndex < targets.Length) 
        {
            // Hedefe doğru hareket et
            transform.position = Vector3.MoveTowards(
                transform.position, 
                targets[gecerliTargetIndex].position, 
                speed * Time.deltaTime
            );

            // Hedefe ulaştıysa bir sonraki hedefe geç
            if (Vector3.Distance(transform.position, targets[gecerliTargetIndex].position) < 0.1f) 
            {
                // Son waypoint'e geldi mi kontrol et (Base tag'i)
                if (targets[gecerliTargetIndex].CompareTag("Base"))
                {
                    // Base'e geldi - saldırı moduna geç
                    hasReachedEnd = true;
                    AttackBase();
                    return;
                }
                
                gecerliTargetIndex++;
            }
        }
        else 
        {
            // Son noktaya ulaştı - saldırı moduna geç
            hasReachedEnd = true;
            AttackBase();
        }
    }
    
    void AttackBase()
    {
        // Hareket animasyonunu durdur
        PlayAnimation("isMoving", false);
        
        // Saldırı animasyonu (Trigger)
        PlayAnimation("isAttack", true);
        
        // Base'e saldır
        if (levelKontroller != null)
        {
            levelKontroller.TakeDamage(damage);
        }
        
        // Saldırı animasyonu bitince yok ol
        Invoke("DestroyEnemy", 1f);
    }
    
    void DestroyEnemy()
    {
        Destroy(gameObject);
    }
    
    public void TakeDamage(int damageAmount)
    {
        health -= damageAmount;
        
        if (health <= 0)
        {
            Die();
        }
    }
    
    void Die()
    {
        // Hareket animasyonunu durdur
        PlayAnimation("isMoving", false);
        
        // Ölüm animasyonu (Trigger)
        PlayAnimation("isDead", false);
        
        if (levelKontroller != null)
        {
            levelKontroller.enemyCount--;
            levelKontroller.OnEnemyKilled(isBoss);
            levelKontroller.RemoveEnemyFromList(gameObject);
        }
        
        // Collider'ı devre dışı bırak
        Collider2D col = GetComponent<Collider2D>();
        if (col != null) col.enabled = false;
        
        // Hızlı ölüm
        Invoke("DestroyEnemy", 0.5f);
    }
    
    public void SetAsBoss()
    {
        isBoss = true;
        health *= 3; // Boss daha fazla can
        damage *= 2; // Boss daha fazla hasar
        speed *= 0.7f; // Boss daha yavaş
        
        // Boss efektleri
        AddBossEffects();
    }
    
    void AddBossEffects()
    {
        // Boss için kırmızı glow efekti
        Renderer renderer = GetComponent<Renderer>();
        if (renderer != null)
        {
            // Kırmızı renk ekle
            renderer.material.color = Color.red;
            
            // Glow efekti için emission
            if (renderer.material.HasProperty("_EmissionColor"))
            {
                renderer.material.SetColor("_EmissionColor", Color.red * 0.5f);
                renderer.material.EnableKeyword("_EMISSION");
            }
        }
        
        // Boss için büyütme efekti (daha az büyütme)
        transform.localScale *= 1.2f;
        
        // Boss için parçacık efekti (isteğe bağlı)
        AddParticleEffect();
        
        Debug.Log("BOSS EFFECTS APPLIED!");
    }
    
    void AddParticleEffect()
    {
        // Basit parçacık efekti
        GameObject particleEffect = new GameObject("BossParticles");
        particleEffect.transform.SetParent(transform);
        particleEffect.transform.localPosition = Vector3.zero;
        
        // Parçacık sistemi ekle
        ParticleSystem particles = particleEffect.AddComponent<ParticleSystem>();
        var main = particles.main;
        main.startColor = Color.red;
        main.startSize = 0.1f;
        main.startSpeed = 1f;
        main.maxParticles = 50;
        
        var emission = particles.emission;
        emission.rateOverTime = 10f;
        
        Debug.Log("BOSS PARTICLE EFFECT ADDED!");
    }
    
    // Warrior'a saldırı kontrolü
    void CheckAndAttackWarrior()
    {
        if (warrior == null) return;
        
        // Warrior'a mesafe kontrolü
        float distanceToWarrior = Vector3.Distance(transform.position, warrior.transform.position);
        
        if (distanceToWarrior <= attackRange)
        {
            // Saldırı cooldown kontrolü
            if (Time.time - lastAttackTime >= attackCooldown)
            {
                AttackWarrior();
                lastAttackTime = Time.time;
            }
        }
    }
    
    // Warrior'a saldırı (Raycast ile)
    void AttackWarrior()
    {
        if (warrior == null) return;
        
        // Saldırı animasyonu
        PlayAnimation("isAttack", true);
        
        // Raycast ile warrior'ı hedefle
        Vector2 directionToWarrior = (warrior.transform.position - transform.position).normalized;
        Vector2 raycastStart = transform.position;
        
        // Raycast at
        RaycastHit2D hit = Physics2D.Raycast(raycastStart, directionToWarrior, attackRange);
        
        if (hit.collider != null && hit.collider.gameObject == warrior.gameObject)
        {
            // Warrior'a hasar ver
            warrior.TakeDamage(damage);
            Debug.Log($"🎯 Enemy raycast ile warrior'a {damage} hasar verdi!");
        }
        else
        {
            Debug.Log($"❌ Enemy raycast ıskaladı!");
        }
        
        // Debug raycast çizgisi
        Debug.DrawRay(raycastStart, directionToWarrior * attackRange, Color.red, 0.5f);
    }
    
    // Enemy tipine göre ayarları uygula
    void ApplyEnemyTypeSettings()
    {
        // SpriteRenderer'ı bul
        SpriteRenderer spriteRenderer = GetComponent<SpriteRenderer>();
        if (spriteRenderer == null) 
        {
            Debug.LogWarning($"❌ {gameObject.name} - SpriteRenderer bulunamadı! Add Component → Sprite Renderer");
            return;
        }
        
        switch (enemyType)
        {
            case EnemyType.Normal: // Sarı - Orta hız, orta can, orta hasar
                spriteRenderer.color = Color.yellow;
                speed = 15f;
                health = 100;
                damage = 10;
                break;
                
            case EnemyType.Fast: // Yeşil - Hızlı, az can, çok hasar
                spriteRenderer.color = Color.green;
                speed = 25f;
                health = 50;
                damage = 20;
                break;
                
            case EnemyType.Slow: // Kırmızı - Yavaş, çok canlı, az hasar
                spriteRenderer.color = Color.red;
                speed = 8f;
                health = 200;
                damage = 5;
                break;
                
            case EnemyType.Speedy: // Mavi - Çok hızlı, az can, orta hasar
                spriteRenderer.color = Color.blue;
                speed = 35f;
                health = 30;
                damage = 15;
                break;
        }
    }
    
    // Billboard efekti - karakteri kamera yönüne çevir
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
            transform.localScale = new Vector3(3f, 3f, 3f);
        }
    }
    
    // TakeDamage ve Die metodları zaten mevcut - duplicate kaldırıldı
    
    // Animasyon kontrol fonksiyonu
    void PlayAnimation(string parameterName, bool value)
    {
        if (animator != null)
        {
            // Bool parametresi için (isMoving)
            if (parameterName == "isMoving")
            {
                animator.SetBool(parameterName, value);
            }
            // Trigger parametresi için (isAttack, isDead) - Güvenli kontrol
            else if (parameterName == "isAttack")
            {
                animator.SetTrigger(parameterName);
            }
            else if (parameterName == "isDead")
            {
                // isDead parametresi varsa trigger et, yoksa Die parametresini dene
                if (HasParameter(parameterName))
                {
                    animator.SetTrigger(parameterName);
                    Debug.Log($"✅ {gameObject.name} - isDead animasyonu oynatıldı!");
                }
                else if (HasParameter("Die"))
                {
                    // WoodGolem için Die parametresini kullan
                    animator.SetTrigger("Die");
                    Debug.Log($"✅ {gameObject.name} - Die animasyonu oynatıldı!");
                }
                else
                {
                    Debug.LogWarning($"❌ {gameObject.name} - Animator'da '{parameterName}' veya 'Die' parametresi bulunamadı!");
                    Debug.LogWarning($"🔍 {gameObject.name} - Animator Controller: {(animator.runtimeAnimatorController != null ? animator.runtimeAnimatorController.name : "NULL")}");
                }
            }
        }
    }
    
    // Animator'da parametre var mı kontrol et
    bool HasParameter(string parameterName)
    {
        if (animator == null)
        {
            Debug.LogWarning($"❌ {gameObject.name} - Animator component bulunamadı!");
            return false;
        }
        
        if (animator.runtimeAnimatorController == null)
        {
            Debug.LogWarning($"❌ {gameObject.name} - Animator Controller atanmamış!");
            return false;
        }
        
        Debug.Log($"🔍 {gameObject.name} - Animator parametreleri kontrol ediliyor...");
        
        foreach (AnimatorControllerParameter param in animator.parameters)
        {
            Debug.Log($"📋 {gameObject.name} - Parametre: {param.name} (Type: {param.type})");
            if (param.name == parameterName)
            {
                Debug.Log($"✅ {gameObject.name} - '{parameterName}' parametresi bulundu!");
                return true;
            }
        }
        
        Debug.LogWarning($"❌ {gameObject.name} - '{parameterName}' parametresi bulunamadı!");
        return false;
    }
}

