# Tower Defence Game - Unity 3D

## 🎮 Oyun Motoru ve Versiyonu
- **Oyun Motoru:** Unity 2022.3 LTS
- **Platform:** Windows PC
- **Render Pipeline:** Built-in Render Pipeline
- **Input System:** New Input System Package

## 🎯 Proje Açıklaması
Bu proje, **Tower Defence** türünde bir oyunun temel prototipidir. 3D bir dünya içerisinde 2D sprite'lar kullanılarak karakterler ve düşmanlar temsil edilmiştir.

## 🏗️ Teknik Yapı

### **3D Dünya + 2D Sprite Sistemi**
- **3D Environment:** 3D harita ve kamera sistemi
- **2D Characters:** SpriteRenderer ile 2D karakterler
- **Billboard Tekniği:** Karakterler her zaman kameraya bakar
- **Hybrid System:** 2D sprite'lar 3D dünyada hareket eder

### **Kamera Sistemi**
- **Kamera Açısı:** 45° X ekseni rotasyonu
- **Perspektif:** İsometrik görünüm
- **Billboard:** Karakterler kameraya doğru döner
- **Sabit Boyut:** Karakterler mesafeye göre büyümez/küçülmez

#### **Kamera Açısı Tercih Sebepleri:**
1. **İsometrik Görünüm:** Tower Defence oyunları için ideal perspektif
2. **2D Sprite Uyumu:** 45° açı 2D karakterlerin en iyi görünmesini sağlar
3. **Taktiksel Görüş:** Oyuncu haritayı ve düşmanları net görebilir
4. **Klasik TD Deneyimi:** Geleneksel Tower Defence oyunlarının standart açısı
5. **Billboard Optimizasyonu:** Bu açıda billboard efekti en verimli çalışır

## 🎮 Oyun Mekanikleri

### **Oyuncu Kontrolü**
- **Hareket:** WASD tuşları ile 2D hareket (3D dünyada Z ekseni)
- **Saldırı:** Sol tık ile düşmanlara saldırı
- **Sistem:** OverlapCircle ile en yakın düşmana otomatik saldırı
- **Hasar:** 50 hasar, 200 birim menzil

### **Düşman Sistemi**
- **Wave Based:** Dalga dalga düşman spawn
- **Waypoint Takibi:** Düşmanlar belirli yolu takip eder
- **Enemy Types:** 4 farklı düşman tipi (Normal, Fast, Slow, Speedy)
- **Renk Sistemi:** Her tip farklı renkte (Sarı, Yeşil, Kırmızı, Mavi) - *Not: Renk değişimi kodda mevcut ancak görsel olarak uygulanmıyor*
- **Stats Sistemi:** Her tip farklı özelliklere sahip:
  - **Normal (Sarı):** 100 can, 15 hız, 10 hasar
  - **Fast (Yeşil):** 50 can, 25 hız, 20 hasar  
  - **Slow (Kırmızı):** 200 can, 8 hız, 5 hasar
  - **Speedy (Mavi):** 30 can, 35 hız, 15 hasar
- **Saldırı Sistemi:** Düşmanlar sadece base'e saldırır (warrior'a saldırı sistemi mevcut değil)
- **Base Saldırısı:** Sadece son waypoint'te (Base tag'li) base'e saldırır

### **Tower Sistemi**
- **Tower Placement:** T tuşu ile tower yerleştirme
- **Otomatik Hedefleme:** Tower en yakın düşmanı bulur
- **Bullet System:** Tower'lar bullet ile saldırır
- **Tower Stats:** 20 menzil, 25 hasar, 5 attack speed
- **Maliyet:** 100 para (UI'da gösterilir)

### **UI Sistemi**
- **Main Menu:** Play, Quit butonları
- **In-Game UI:** Health, Money, Wave, Enemy Count
- **Game Over:** Restart, Main Menu butonları
- **Tower Shop:** Para durumuna göre renk değişimi
- **Health Display:** Hem base hem warrior health'i gösterir

### **Boss Sistemi**
- **Spawn:** Her 3 wave'de bir boss
- **Boyut:** 3x büyük (3f scale)
- **Billboard:** Kamera yönüne döner
- **Özellikler:** 2.5x can, 0.8x hız, 1.5x hasar

### **I-Frame Sistemi**
- **Hasar Alma:** 1 saniye dokunulmazlık
- **Görsel Efekt:** Yanıp sönme (şeffaflık)
- **Dirilme:** Dirilince de I-frame aktif

## 🎨 Görsel Sistem

### **Billboard Tekniği**
Karakterler her zaman kameraya doğru bakar, böylece oyuncu her açıdan karakteri net görebilir. Bu teknik özellikle 2D sprite'ların 3D dünyada kullanılmasında kritik önem taşır.

### **2D/3D Hybrid**
- **SpriteRenderer:** 2D görsel
- **Transform:** 3D pozisyon ve rotasyon
- **Rigidbody2D:** 2D fizik
- **Collider2D:** 2D çarpışma

## 🚀 Performance Optimizasyonu

### **Animasyon Sayısı**
- **Hedef:** 1500-2500 aktif animasyon
- **Max Enemies:** 50 eş zamanlı düşman
- **Wave Sistemi:** 10+ düşman per wave
- **Spawn Hızı:** 0.2s aralık

### **Optimizasyon Teknikleri**
- **Object Pooling:** Enemy prefab'ları yeniden kullanım
- **Debug Log Temizliği:** Console spam azaltma
- **Memory Management:** Gereksiz referanslar temizleme

## 🎮 Kontroller

### **Oyuncu Kontrolü**
- **WASD:** Hareket
- **Sol Tık:** Saldırı
- **Enter:** Next Wave (hızlandırma)

### **Input System**
- **New Input System:** Modern Unity input
- **InputAction:** Action-based input
- **Enable/Disable:** Runtime input kontrolü

## 📁 Proje Yapısı

```
Assets/
├── Scripts/
│   ├── WorriorController.cs      # Oyuncu kontrolü
│   ├── EnemyController.cs        # Düşman AI
│   ├── LevelKontroller.cs        # Wave ve oyun yönetimi
│   ├── TowerController.cs        # Tower sistemi
│   ├── TowerPlacer.cs           # Tower yerleştirme
│   └── EkranHesaplayici.cs      # Screen-to-world conversion
├── Prefabs/
│   ├── Warrior                   # Oyuncu karakteri
│   ├── Enemy                     # Düşman prefab
│   └── Boss                      # Boss prefab
└── Scenes/
    └── MainScene                 # Ana oyun sahnesi
```

## 🔧 Teknik Detaylar

### **Raycast Sistemi**
- **Warrior:** OverlapCircle ile düşman bulma
- **Enemy:** Sadece base'e saldırı (warrior'a saldırı sistemi mevcut değil)
- **LayerMask:** Collision filtering

### **Bullet Sistemi**
- **Tower Bullets:** Otomatik hedefleme sistemi
- **Collision Detection:** 2D/3D hybrid collision
- **Bullet Filtering:** Bullet-bullet ve bullet-warrior çarpışması engellenir
- **Target Finding:** En yakın düşmanı otomatik bulur

### **Input System**
- **New Input System:** Modern Unity input sistemi
- **InputAction:** Action-based input management
- **Key Bindings:** Programmatic key assignment
- **Enable/Disable:** Runtime input kontrolü

### **UI Quality Optimization**
- **Canvas Scaler:** Scale With Screen Size
- **TextMeshPro:** Distance Field rendering
- **Font Assets:** Custom font creation
- **Pixel Perfect:** Crisp UI rendering

### **Wave Sistemi**
- **Otomatik Geçiş:** 4 saniye bekleme
- **Hızlandırma:** Enter tuşu ile
- **Boss Wave:** Her 3 wave'de bir
- **Enemy Artışı:** Her wave'de +5 düşman

### **Fizik Sistemi**
- **2D Physics:** Rigidbody2D, Collider2D
- **3D Movement:** Transform.position ile Z ekseni
- **Gravity:** Kapalı (2D karakterler için)

## 📚 Öğrenilen Konular (Yeni Başlayanlar İçin)

### **Unity Temelleri**
- **GameObject ve Component:** Objeler ve script'lerin ilişkisi
- **Prefab Sistemi:** Yeniden kullanılabilir objeler
- **Transform:** Pozisyon, rotasyon, ölçek kontrolü
- **Inspector:** Obje özelliklerini düzenleme

### **Scripting (C#)**
- **MonoBehaviour:** Unity script'lerinin temel sınıfı
- **Start() ve Update():** Script yaşam döngüsü
- **Public/Private:** Değişken erişim seviyeleri
- **GetComponent:** Objelerden component alma
- **FindFirstObjectByType:** Sahne içinde obje bulma

### **Input Sistemi**
- **InputAction:** Modern Unity input sistemi
- **Key Bindings:** Tuş atamaları
- **Enable/Disable:** Runtime input kontrolü
- **WasPressedThisFrame:** Tek seferlik input kontrolü

### **UI Sistemi**
- **Canvas:** UI elementlerinin ana container'ı
- **Panel:** UI grupları için container
- **TextMeshPro:** Gelişmiş text sistemi
- **Button Events:** Buton tıklama olayları
- **Canvas Scaler:** Farklı ekran boyutları için ölçeklendirme

### **Collision Detection**
- **OnTriggerEnter2D:** 2D çarpışma algılama
- **CompareTag:** Tag kontrolü
- **LayerMask:** Çarpışma filtreleme
- **Physics2D.OverlapCircleAll:** Dairesel alan tarama

### **Animasyon Sistemi**
- **Animator:** Animasyon kontrolü
- **SetBool:** Boolean animasyon parametreleri
- **SetTrigger:** Trigger animasyon parametreleri
- **HasParameter:** Animasyon parametresi kontrolü

### **Enemy Type Sistemi**
- **Enum System:** EnemyType enum ile tip tanımlama
- **Stats Variation:** Her tip için farklı can, hız, hasar değerleri
- **Color System:** SpriteRenderer.color ile renk değişimi (görsel olarak uygulanmıyor)
- **ApplyEnemyTypeSettings:** Tip ayarlarını otomatik uygulama

### **Debug ve Hata Ayıklama**
- **Debug.Log:** Console'a mesaj yazma
- **Console Window:** Hata ve mesaj görüntüleme
- **Inspector Debugging:** Obje durumunu kontrol etme
- **Error Messages:** Hata mesajlarını anlama

## 🎯 Varsayımlar ve Notlar

### **Varsayımlar**
- Oyuncu Unity Editor'da test edecek
- Windows platformu için optimize edildi
- 2D sprite'lar 3D dünyada çalışacak
- Billboard tekniği kullanılacak

### **Açıklamalar**
- **Hybrid System:** 2D karakterler 3D dünyada
- **Billboard:** Her zaman kameraya bakma
- **Performance:** 1500+ animasyon hedefi
- **Scalability:** Wave sistemi ile zorluk artışı

### **Notlar**
- Boss billboard efekti aktif
- I-frame sistemi çalışıyor
- Renk sistemi ile düşman çeşitliliği
- Enter tuşu ile wave hızlandırma
- Tower sistemi tam çalışır durumda
- UI kalite optimizasyonu yapıldı

## 🚀 Kurulum ve Çalıştırma

1. **Unity 2022.3 LTS** yükleyin
2. Projeyi Unity'de açın
3. **MainScene**'i yükleyin
4. **Play** butonuna basın
5. **WASD** ile hareket edin
6. **Sol tık** ile saldırın
7. **Enter** ile wave hızlandırın

## 📊 Performance Hedefleri

- **FPS:** 30+ FPS korunmalı
- **Animasyon:** 1500-2500 aktif
- **Memory:** Leak-free
- **Stres Test:** 5000+ animasyon (extra)

## 🎮 Oyun Döngüsü

1. **Wave Başlar** → Düşmanlar spawn olur
2. **Düşmanlar Yolu Takip Eder** → Waypoint'leri takip
3. **Oyuncu Saldırır** → En yakın düşmana hasar
4. **Düşmanlar Saldırır** → Warrior'a raycast ile
5. **Wave Tamamlanır** → Enter ile hızlandır
6. **Boss Wave** → Her 3 wave'de boss

---

**Geliştirici:** AI Assistant  
**Tarih:** 2024  
**Versiyon:** 1.0  
**Platform:** Unity 2022.3 LTS
