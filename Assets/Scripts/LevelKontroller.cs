using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using UnityEngine.InputSystem;

public class LevelKontroller : MonoBehaviour
{
    [Header("Level Settings")]
    public int baseHealth = 100;
    public int currentHealth;
    public int enemyCount = 0;
    public int maxEnemies = 50; // Animasyon sayısını artır
    public int bossWaveInterval = 3; // Her 3 wave'de bir boss
    public int playerMoney = 100; // Oyuncu parası
    public int moneyPerEnemy = 10; // Enemy başına para
    public int moneyPerWave = 25; // Wave başına bonus para
    
    [Header("Spawn Settings")]
    public GameObject enemyPrefab;
    public GameObject bossPrefab; // Prefab2 - Boss
    public GameObject spawnPoint;
    public Transform[] waypoints;
    
    [Header("Wave Settings")]
    public float waveDelay = 5f; // Wave arası süre (5 saniye - ideal)
    public float enemySpawnDelay = 0.6f; // Enemy spawn hızı (daha hızlı)
    public int baseEnemiesPerWave = 10; // Temel enemy sayısı (animasyon artırma)
    public int enemiesIncreasePerWave = 5; // Her wave'de artış (animasyon artırma)
    public float bossHealthMultiplier = 2.5f; // Boss can çarpanı
    public float bossSpeedMultiplier = 0.8f; // Boss hız çarpanı
    
    [Header("Input Settings")]
    public InputAction nextWaveAction; // Next Wave tuşu
    
    public int currentWave = 0;
    private bool isSpawning = false;
    private bool gameOver = false;
    private bool waveCompleted = false; // Wave tamamlandı mı?
    
    // Enemy takip sistemi
    private List<GameObject> activeEnemies = new List<GameObject>();
    
    void Start()
    {
        currentHealth = baseHealth;
        
        // Next Wave tuşunu kodla ata
        nextWaveAction = new InputAction("NextWave");
        nextWaveAction.AddBinding("<Keyboard>/enter");
        
        // WaveManager'ı başlatma - UI kontrolünde olacak
        Debug.Log("LevelKontroller hazır! UI'den başlatılacak.");
    }
    
    // UI'den çağrılacak metod
    public void StartWaveManager()
    {
        StartCoroutine(WaveManager());
        Debug.Log("Wave Manager başlatıldı!");
    }
    
    void OnEnable()
    {
        nextWaveAction.Enable();
    }
    
    void OnDisable()
    {
        nextWaveAction.Disable();
    }

    void Update()
    {
        // Oyun bitti mi kontrol et
        if (currentHealth <= 0 && !gameOver)
        {
            GameOver();
        }
        
        // Enter tuşu ile wave hızlandırma (Update'de gerekli değil, WaveManager'da hallediliyor)
        
        // Tüm düşmanlar öldü mü ve spawn bitmiş mi kontrol et
        if (enemyCount == 0 && !isSpawning && currentWave > 0 && !waveCompleted)
        {
            WaveCompleted();
        }
        
    }
    
    IEnumerator WaveManager()
    {
        while (!gameOver)
        {
            currentWave++;
            int enemiesThisWave = baseEnemiesPerWave + (currentWave - 1) * enemiesIncreasePerWave;
            
            // Boss wave'i mi kontrol et
            bool isBossWave = (currentWave % bossWaveInterval == 0);
            
            yield return StartCoroutine(SpawnWave(isBossWave));
            
            // Wave arası bekle (Enter tuşu ile hızlandırılabilir)
            float waitTime = waveDelay;
            while (waitTime > 0 && !gameOver)
            {
                // Enter tuşu basılırsa bekleme süresini sıfırla
                if (nextWaveAction.WasPressedThisFrame())
                {
                    waitTime = 0;
                    Debug.Log("🚀 Enter tuşu ile hızlandırıldı!");
                }
                
                waitTime -= Time.deltaTime;
                yield return null;
            }
        }
    }
    
    IEnumerator SpawnWave(bool isBossWave)
    {
        isSpawning = true;
        
        if (isBossWave)
        {
            // Boss wave: Normal düşmanlar + Boss
            int enemiesThisWave = baseEnemiesPerWave + (currentWave - 1) * enemiesIncreasePerWave;
            
            // Önce normal düşmanları spawn et
            for (int i = 0; i < enemiesThisWave; i++)
            {
                SpawnEnemy();
                yield return new WaitForSeconds(enemySpawnDelay);
            }
            
            // Sonra boss spawn et
            SpawnBoss();
            yield return new WaitForSeconds(enemySpawnDelay * 2); // Boss için daha uzun bekle
        }
        else
        {
            // Normal düşmanları spawn et (zorluğa göre artan sayı)
            int enemiesThisWave = baseEnemiesPerWave + (currentWave - 1) * enemiesIncreasePerWave;
            
            for (int i = 0; i < enemiesThisWave; i++)
            {
                SpawnEnemy();
                yield return new WaitForSeconds(enemySpawnDelay);
            }
        }
        
        isSpawning = false;
    }
    
    void SpawnEnemy()
    {
        if (spawnPoint != null && enemyPrefab != null)
        {
            GameObject newEnemy = Instantiate(enemyPrefab, spawnPoint.transform.position, Quaternion.identity);
            EnemyController enemyController = newEnemy.GetComponent<EnemyController>();
            
            if (enemyController != null)
            {
                enemyController.targets = waypoints;
                
                // Rastgele enemy tipi seç
                EnemyType randomType = GetRandomEnemyType();
                enemyController.enemyType = randomType;
                
                // Enemy'yi listeye ekle
                activeEnemies.Add(newEnemy);
            }
        }
    }
    
    // Rastgele enemy tipi seç
    EnemyType GetRandomEnemyType()
    {
        int random = Random.Range(0, 4);
        switch (random)
        {
            case 0: return EnemyType.Normal;   // Sarı
            case 1: return EnemyType.Fast;     // Yeşil
            case 2: return EnemyType.Slow;     // Kırmızı
            case 3: return EnemyType.Speedy;   // Mavi
            default: return EnemyType.Normal;
        }
    }
    
    void SpawnBoss()
    {
        Debug.Log($"SpawnBoss çağrıldı! spawnPoint: {spawnPoint != null}, bossPrefab: {bossPrefab != null}");
        
        if (spawnPoint != null && bossPrefab != null)
        {
            // Boss'u çok yüksekte spawn et, sonra yerin üstüne düşür
            Vector3 highSpawnPos = spawnPoint.transform.position;
            highSpawnPos.y += 10f; // Çok yüksekte spawn et
            
            GameObject newBoss = Instantiate(bossPrefab, highSpawnPos, Quaternion.identity);
            Debug.Log($"Boss yüksek pozisyonda spawn: {highSpawnPos}");
            
            // Boss'u yerin üstüne zorla yerleştir
            Vector3 groundPos = spawnPoint.transform.position;
            groundPos.y += 1f; // Spawn point'in 1 birim üstüne yerleştir
            
            newBoss.transform.position = groundPos;
            
            // Boss boyutunu büyüt (görünür olması için)
            newBoss.transform.localScale = new Vector3(5f, 5f, 5f);
            Debug.Log($"Boss zorla yerin üstüne yerleştirildi: {groundPos}, Boyut: {newBoss.transform.localScale}");
            
            // Boss'un collider'ını kontrol et ve ayarla
            Collider2D bossCollider = newBoss.GetComponent<Collider2D>();
            if (bossCollider != null)
            {
                // Collider'ın offset'ini sıfırla
                bossCollider.offset = Vector2.zero;
                Debug.Log("Boss collider offset sıfırlandı");
            }
            
            EnemyController bossController = newBoss.GetComponent<EnemyController>();
            
            if (bossController != null)
            {
                bossController.targets = waypoints;
                bossController.SetAsBoss(); // Boss özelliklerini ayarla
                
                // Boss özel ayarları
                bossController.health = Mathf.RoundToInt(bossController.health * bossHealthMultiplier);
                bossController.speed *= bossSpeedMultiplier;
                bossController.damage = Mathf.RoundToInt(bossController.damage * 1.5f); // Boss daha fazla hasar
                
                // Boss'a billboard efekti ekle
                bossController.useBillboard = true;
                
                // Boss'u listeye ekle
                activeEnemies.Add(newBoss);
                Debug.Log($"BOSS SPAWN! Health: {bossController.health}, Speed: {bossController.speed}, Damage: {bossController.damage}, Billboard: ON");
                Debug.Log($"Boss spawn edildi! Toplam enemy sayısı: {activeEnemies.Count}");
            }
            else
            {
                Debug.LogError("Boss GameObject'inde EnemyController bulunamadı!");
            }
        }
        else
        {
            Debug.LogError($"Boss spawn edilemedi! spawnPoint: {spawnPoint != null}, bossPrefab: {bossPrefab != null}");
        }
    }
    
    public void TakeDamage(int damage)
    {
        currentHealth -= damage;
        Debug.Log($"Base hasar aldı! Kalan can: {currentHealth}");
        
        if (currentHealth <= 0)
        {
            currentHealth = 0;
        }
    }
    
    void GameOver()
    {
        gameOver = true;
        Debug.Log("OYUN BİTTİ! Base yok edildi!");
        
        // UIController'a Game Over'ı bildir
        UIController uiController = FindFirstObjectByType<UIController>();
        if (uiController != null)
        {
            uiController.ShowGameOver();
        }
    }
    
    public void RestartLevel()
    {
        currentHealth = baseHealth;
        currentWave = 0;
        enemyCount = 0;
        gameOver = false;
        StopAllCoroutines();
        StartCoroutine(WaveManager());
    }
    
    // Para sistemi
    public void AddMoney(int amount)
    {
        playerMoney += amount;
        Debug.Log($"Para eklendi! Yeni para: {playerMoney}");
    }
    
    public bool SpendMoney(int amount)
    {
        if (playerMoney >= amount)
        {
            playerMoney -= amount;
            Debug.Log($"Para harcandı! Kalan para: {playerMoney}");
            return true;
        }
        else
        {
            Debug.Log("Yetersiz para!");
            return false;
        }
    }
    
    // Enemy öldüğünde para ver
    public void OnEnemyKilled(bool isBoss = false)
    {
        int reward = isBoss ? moneyPerEnemy * 3 : moneyPerEnemy;
        AddMoney(reward);
        Debug.Log($"Enemy öldü! Ödül: {reward} para");
    }
    
    // Enemy'yi listeden çıkar
    public void RemoveEnemyFromList(GameObject enemy)
    {
        if (activeEnemies.Contains(enemy))
        {
            activeEnemies.Remove(enemy);
            Debug.Log($"Enemy listeden çıkarıldı! Kalan enemy sayısı: {activeEnemies.Count}");
        }
    }
    
    // Aktif enemy sayısını döndür
    public int GetActiveEnemyCount()
    {
        return activeEnemies.Count;
    }
    
    // Enemy listesini temizle (ölü enemy'leri çıkar)
    public void CleanEnemyList()
    {
        activeEnemies.RemoveAll(enemy => enemy == null);
        Debug.Log($"Enemy listesi temizlendi! Aktif enemy sayısı: {activeEnemies.Count}");
    }
    
    // Wave tamamlandı
    void WaveCompleted()
    {
        waveCompleted = true;
        Debug.Log($"🎉 Wave {currentWave} tamamlandı! Next Wave için tuşa basın...");
        
        // Wave bonus para ver
        AddMoney(moneyPerWave);
    }
    
    // Next Wave başlat (artık gerekli değil, WaveManager'da hallediliyor)
    
    // Wave tamamlandığında bonus para
    public void OnWaveCompleted()
    {
        AddMoney(moneyPerWave);
        Debug.Log($"Wave tamamlandı! Bonus: {moneyPerWave} para");
    }
    
    // UI için gerekli bilgileri döndür
    public int GetCurrentHealth() => currentHealth;
    public int GetMaxHealth() => baseHealth;
    public int GetCurrentWave() => currentWave;
    public int GetEnemyCount() => enemyCount;
    public int GetPlayerMoney() => playerMoney;
}
