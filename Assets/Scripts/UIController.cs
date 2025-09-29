using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.SceneManagement;

public class UIController : MonoBehaviour
{
    [Header("Main Menu UI")]
    [SerializeField] GameObject mainMenuPanel; // İsteğe bağlı
    [SerializeField] GameObject gamePanel; // İsteğe bağlı
    [SerializeField] GameObject gameOverPanel; // İsteğe bağlı
    
    [Header("Main Menu Elements")]
    [SerializeField] TextMeshProUGUI gameTitleText;
    [SerializeField] Button playButton;
    [SerializeField] Button quitButton;
    // Background Image kaldırıldı - direkt oyun gözükecek
    
    [Header("Game UI Elements")]
    [SerializeField] TextMeshProUGUI baseHealthText; // Base canı
    [SerializeField] TextMeshProUGUI warriorHealthText; // Warrior canı
    [SerializeField] TextMeshProUGUI moneyText;
    [SerializeField] TextMeshProUGUI waveText;
    [SerializeField] TextMeshProUGUI enemyCountText;
    
    [Header("Tower Shop UI")]
    [SerializeField] TextMeshProUGUI towerText; // "TOWER" yazısı
    
    [Header("Game Over Elements")]
    [SerializeField] TextMeshProUGUI gameOverText;
    [SerializeField] Button restartButton;
    [SerializeField] Button mainMenuButton;
    
    [Header("References")]
    private LevelKontroller levelController;
    
    void Start()
    {
        // Referansları bul
        levelController = FindFirstObjectByType<LevelKontroller>();
        
        // Başlangıç durumu
        ShowMainMenu();
        
        // Oyunu duraklat
        Time.timeScale = 0f;
    }
    
    void Update()
    {
        // Oyun aktifse UI'yi güncelle
        if (gamePanel.activeInHierarchy && levelController != null)
        {
            UpdateGameUI();
            UpdateTowerButton();
        }
    }
    
    
    // Ana menüyü göster
    void ShowMainMenu()
    {
        mainMenuPanel.SetActive(true);
        gamePanel.SetActive(false);
        gameOverPanel.SetActive(false);
        
        // Oyun başlığı Unity Inspector'da ayarlanacak
    }
    
    // Oyunu başlat
    public void StartGame()
    {
        mainMenuPanel.SetActive(false);
        gamePanel.SetActive(true);
        gameOverPanel.SetActive(false);
        
        // Oyunu devam ettir
        Time.timeScale = 1f;
        
        // Wave Manager'ı başlat
        if (levelController != null)
        {
            levelController.StartWaveManager();
        }
        
        Debug.Log("Oyun başlatıldı!");
    }
    
    // Oyunu yeniden başlat
    public void RestartGame()
    {
        // Sahneyi yeniden yükle
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
    
    // Ana menüye dön
    public void ReturnToMainMenu()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
    
    // Oyundan çık
    public void QuitGame()
    {
        #if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
        #else
            Application.Quit();
        #endif
    }
    
    
    // Tower text'ini güncelle
    void UpdateTowerButton()
    {
        if (towerText != null && levelController != null)
        {
            int towerCost = 50; // Tower maliyeti
            bool canAfford = levelController.playerMoney >= towerCost;
            
            if (canAfford)
            {
                // Para yeterli - aktif renk (yeşil)
                towerText.text = "TOWER";
                towerText.color = Color.green;
            }
            else
            {
                // Para yetersiz - pasif renk (kırmızı/gri)
                towerText.text = "TOWER";
                towerText.color = Color.red;
            }
        }
    }
    
    // Oyun bitti
    public void ShowGameOver()
    {
        gamePanel.SetActive(false);
        gameOverPanel.SetActive(true);
        
        // Oyunu duraklat
        Time.timeScale = 0f;
        
        if (gameOverText != null)
        {
            gameOverText.text = "GAME OVER!\nBase Destroyed!";
        }
    }
    
    // Oyun UI'sini güncelle
    void UpdateGameUI()
    {
        if (levelController == null) return;
        
        // Base canı güncelle
        if (baseHealthText != null)
        {
            baseHealthText.text = $"Base Health: {levelController.currentHealth}/{levelController.baseHealth}";
        }
        
        // Warrior canı güncelle
        if (warriorHealthText != null)
        {
            WorriorController warrior = FindFirstObjectByType<WorriorController>();
            if (warrior != null)
            {
                warriorHealthText.text = $"Warrior Health: {warrior.currentHealth}/{warrior.maxHealth}";
            }
        }
        
        // Para güncelle
        if (moneyText != null)
        {
            moneyText.text = $"Money: {levelController.playerMoney}";
        }
        
        // Wave güncelle
        if (waveText != null)
        {
            waveText.text = $"Wave: {levelController.currentWave}";
        }
        
        // Enemy sayısı güncelle
        if (enemyCountText != null)
        {
            enemyCountText.text = $"Enemies: {levelController.GetActiveEnemyCount()}";
        }
    }
}
