using UnityEngine;
using UnityEngine.InputSystem;

public class TowerPlacer : MonoBehaviour
{
    [Header("Tower Settings")]
    public GameObject towerPrefab;
    public int towerCost = 50;
    
    [Header("Placement")]
    public LayerMask groundLayer = 1; // Default layer
    public LayerMask towerLayer = 1; // Default layer
    
    private Camera mainCamera;
    private GameObject previewTower;
    private bool isPlacing = false;
    private LevelKontroller levelKontroller;
    
    // Input System
    private InputAction placeAction;
    private InputAction cancelAction;
    private InputAction toggleAction;
    
    void Start()
    {
        mainCamera = Camera.main;
        levelKontroller = FindFirstObjectByType<LevelKontroller>();
        
        // Input System ayarları
        toggleAction = new InputAction("Toggle", InputActionType.Button, "<Keyboard>/t");
        placeAction = new InputAction("Place", InputActionType.Button, "<Mouse>/leftButton");
        cancelAction = new InputAction("Cancel", InputActionType.Button, "<Mouse>/rightButton");
        
        toggleAction.Enable();
        placeAction.Enable();
        cancelAction.Enable();
    }
    
    void OnDestroy()
    {
        toggleAction?.Disable();
        placeAction?.Disable();
        cancelAction?.Disable();
    }
    
    void Update()
    {
        // T tuşu ile tower yerleştirme modunu aç/kapat
        if (toggleAction.triggered)
        {
            if (isPlacing)
            {
                CancelPlacing();
            }
            else
            {
                StartPlacing();
            }
        }
        
        // Sol tık ile tower yerleştir (sadece placement modunda)
        if (placeAction.triggered && isPlacing)
        {
            PlaceTower();
        }
        
        // Sağ tık ile iptal et
        if (cancelAction.triggered)
        {
            CancelPlacing();
        }
        
        // Tower yerleştirme modunda preview göster
        if (isPlacing)
        {
            UpdatePreview();
        }
    }
    
    void StartPlacing()
    {
        if (towerPrefab == null)
        {
            Debug.LogError("Tower Prefab is not assigned!");
            return;
        }
        
        if (levelKontroller != null && levelKontroller.GetPlayerMoney() >= towerCost)
        {
            isPlacing = true;
            
            // Preview tower oluştur
            if (previewTower == null)
            {
                previewTower = Instantiate(towerPrefab);
                TowerController towerController = previewTower.GetComponent<TowerController>();
                if (towerController != null)
                {
                    towerController.enabled = false; // Tower script'ini devre dışı bırak
                }
                
                // Preview için şeffaf yap
                Renderer renderer = previewTower.GetComponent<Renderer>();
                if (renderer != null)
                {
                    Color color = renderer.material.color;
                    color.a = 0.5f;
                    renderer.material.color = color;
                }
            }
            
            Debug.Log("Tower placement mode activated!");
        }
        else
        {
            if (levelKontroller != null)
            {
                Debug.Log("Not enough money! Need: " + towerCost + ", Have: " + levelKontroller.GetPlayerMoney());
            }
            else
            {
                Debug.Log("Not enough money! Need: " + towerCost);
            }
        }
    }
    
    void UpdatePreview()
    {
        if (previewTower != null)
        {
            // Mouse pozisyonunu dünya koordinatına çevir
            Vector2 mousePosition = Mouse.current.position.ReadValue();
            Ray ray = mainCamera.ScreenPointToRay(mousePosition);
            RaycastHit hit;
            
            // Ground layer kontrolü olmadan raycast yap
            if (Physics.Raycast(ray, out hit, Mathf.Infinity))
            {
                Vector3 position = hit.point;
                position.y = 0; // Y eksenini sıfırla
                
                previewTower.transform.position = position;
                
                // Geçerli pozisyon mu kontrol et
                bool canPlace = CanPlaceTower(position);
                
                // Preview rengini değiştir
                Renderer renderer = previewTower.GetComponent<Renderer>();
                if (renderer != null)
                {
                    Color color = canPlace ? Color.green : Color.red;
                    color.a = 0.5f;
                    renderer.material.color = color;
                }
            }
        }
    }
    
    bool CanPlaceTower(Vector3 position)
    {
        // Başka tower var mı kontrol et
        Collider[] towers = Physics.OverlapSphere(position, 1f, towerLayer);
        return towers.Length == 0;
    }
    
    void PlaceTower()
    {
        if (previewTower != null)
        {
            bool canPlace = CanPlaceTower(previewTower.transform.position);
            Debug.Log($"Trying to place tower. Can place: {canPlace}");
            
            if (canPlace && levelKontroller != null)
            {
                // Para kontrolü
                if (levelKontroller.SpendMoney(towerCost))
                {
                    // Gerçek tower oluştur
                    GameObject newTower = Instantiate(towerPrefab, previewTower.transform.position, previewTower.transform.rotation);
                    
                    // Preview'ı yok et
                    Destroy(previewTower);
                    previewTower = null;
                    
                    isPlacing = false;
                    
                    Debug.Log($"Tower placed! Money left: {levelKontroller.GetPlayerMoney()}");
                }
                else
                {
                    Debug.Log("Yetersiz para! Tower yerleştirilemedi.");
                }
            }
            else
            {
                Debug.Log("Cannot place tower here!");
            }
        }
        else
        {
            Debug.Log("Preview tower is null!");
        }
    }
    
    void CancelPlacing()
    {
        if (isPlacing)
        {
            if (previewTower != null)
            {
                Destroy(previewTower);
                previewTower = null;
            }
            
            isPlacing = false;
            Debug.Log("Tower placement cancelled!");
        }
    }
    
    // Para ekleme (test için) - LevelKontroller üzerinden
    public void AddMoney(int amount)
    {
        if (levelKontroller != null)
        {
            levelKontroller.AddMoney(amount);
            Debug.Log($"Money added! Total: {levelKontroller.GetPlayerMoney()}");
        }
    }
}
