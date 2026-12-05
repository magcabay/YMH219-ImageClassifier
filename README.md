# YMH219 - ML.NET ile Görüntü Sınıflandırma

Seçilen bir görüntünün **Daire**, **Kare** veya **Üçgen** kategorilerinden hangisine ait olduğunu tahmin eden bir Windows Forms uygulaması. Model, ML.NET kullanılarak kodla eğitiliyor; tahmin edilen etiket, güven skoru ve bütün sınıfların olasılıkları arayüzde gösteriliyor.

**Ders:** Nesne Tabanlı Programlama (YMH 219)  
**Öğrenci:** Miraç Özcan AĞCABAY - Öğrenci No: 250541002

## Kullanılan Teknolojiler ve NuGet Paketleri

C# / .NET 8, Windows Forms

| Paket | Sürüm | Görevi |
|---|---|---|
| `Microsoft.ML` | 5.0.0 | Veri hattı, eğitim, değerlendirme, tahmin |
| `Microsoft.ML.ImageAnalytics` | 5.0.0 | Görüntü yükleme, boyutlandırma, piksel çıkarma |
| `Microsoft.ML.OnnxTransformer` | 5.0.0 | ONNX modelini ML.NET hattında çalıştırma |
| `Microsoft.ML.OnnxRuntime` | 1.23.2 | ONNX çalışma zamanı |
| `Microsoft.ML.DnnImageFeaturizer.ResNet18` | 0.23.0 | Önceden eğitilmiş ResNet18 modeli |
| `SkiaSharp` | 2.88.8 | Görüntü doğrulama ve veri seti üretimi |

## Veri Seti ve Eğitim Ortamı

| | |
|---|---|
| Kategori sayısı | 3 (Daire, Kare, Üçgen) |
| Eğitim görüntüsü | 180 (her kategoriden 60) |
| Test görüntüsü | 45 (her kategoriden 15) |
| Görüntü boyutu | 224 x 224 PNG |
| Eğitim ortamı | CPU (GPU kullanılmıyor) |
| Test doğruluğu | %100 (45/45) |
| Eğitim süresi | Apple Silicon Mac'te yaklaşık 8 saniye; Windows 11 ARM64 sanal makinede 1 dakikanın altında |

Veri seti internetten indirilmedi; depodaki `VeriUretici` konsol projesiyle üretildi. Her görüntüde şeklin rengi, boyutu, konumu ve açısı rastgele, arka planda küçük gürültü noktaları var. Sabit rastgelelik tohumu kullanıldığı için aynı veri seti yeniden üretilebilir. Doğruluk ölçümü ve süre bu veri setine aittir; doğruluk değeri Mac'te çalıştırılan aynı eğitim kodundan alınmıştır.

## Proje Yapısı

```
ImageClassifier.sln
├── ImageClassifier.Core        # Makine öğrenmesi katmanı (arayüzden bağımsız)
│   ├── GoruntuVerisi.cs        # GoruntuVerisi (girdi) ve ModelCiktisi (çıktı)
│   ├── TahminSonucu.cs         # SinifSkoru, TahminSonucu
│   ├── VeriSetiOkuyucu.cs      # Klasörlerden etiketli veri okuma, görüntü doğrulama
│   ├── MlOrtami.cs             # MLContext hazırlığı
│   ├── ModelEgitici.cs         # Egit() -> EgitimRaporu
│   ├── GoruntuSiniflandirici.cs# Model yükleme, Tahmin(), TopluTahmin()
│   └── SonucYazici.cs          # CsvKaydet()
├── ImageClassifier             # Windows Forms arayüzü (Form1)
├── VeriUretici                 # Veri setini üreten konsol uygulaması
└── VeriSeti
    ├── Egitim/<Kategori>/*.png
    └── Test/<Kategori>/*.png
```

## Nasıl Çalışıyor?

Eğitimde **transfer öğrenme** kullanılıyor: sıfırdan derin ağ eğitmek yerine, hazır eğitilmiş ResNet18 ağı özellik çıkarıcı olarak kullanılıyor.

1. `VeriSetiOkuyucu` her alt klasörü bir kategori kabul edip dosya yolu ve etiket listesi çıkarır.
2. `MapValueToKey` metin etiketlerini sayısal anahtara çevirir.
3. `LoadImages` → `ResizeImages` (224x224) → `ExtractPixels` ile görüntü sayı dizisine dönüşür.
4. `DnnFeaturizeImage` (ResNet18) her görüntüden bir özellik vektörü çıkarır.
5. `LbfgsMaximumEntropy` bu özelliklerden kategoriyi öğrenir. Asıl eğitilen kısım budur.
6. Model `Test` klasöründeki, eğitimde görülmemiş görüntülerle ölçülür ve `model.zip` olarak kaydedilir.
7. Tahminde `GoruntuSiniflandirici` modeli yükler, `PredictionEngine.Predict` çağırır ve skorları kategori adlarıyla eşleştirir.

### Uygulanan ders kavramları
- **Sorumlulukların ayrılması:** eğitim, tahmin, veri okuma ve dosyaya yazma ayrı sınıflarda; arayüz yalnızca bunları çağırıyor.
- **Kapsülleme:** `TahminSonucu` özellikleri dışarıdan değiştirilemiyor; `Etiket`, `Guven`, `EminDegil` skorlardan hesaplanıyor.
- **Yapıcı aşırı yükleme:** `TahminSonucu` başarılı ve hatalı sonuç için iki ayrı yapıcıya sahip.
- **`IDisposable`:** `GoruntuSiniflandirici` tahmin motorunu serbest bırakıyor.
- **Asenkron çalışma:** eğitim ve tahmin `Task.Run` ile arka planda, arayüz donmuyor.

## Kurulum ve Çalıştırma

### Gereksinimler
- Windows 10 veya 11
- .NET 8 SDK (veya .NET masaüstü geliştirme yüküyle Visual Studio 2022)
- İlk derlemede NuGet paketleri için internet bağlantısı

### Adımlar
```bash
git clone https://github.com/magcabay/YMH219-ImageClassifier.git
cd YMH219-ImageClassifier
dotnet run --project ImageClassifier
```
Visual Studio'da: `ImageClassifier.sln` dosyasını açın, `ImageClassifier` projesini başlangıç projesi yapın ve F5'e basın.

Veri setini yeniden üretmek isterseniz (gerekli değil):
```bash
dotnet run --project VeriUretici -- VeriSeti
```

## Kullanım

1. İlk açılışta **Modeli Eğit** düğmesine basın. Model `%AppData%\YMH219-ImageClassifier\model.zip` dosyasına kaydedilir; sonraki açılışlarda otomatik yüklenir.
2. **Görüntü Seç...** ile bir görüntü açın. Görüntü, tahmin, güven skoru ve bütün sınıfların olasılıkları gösterilir.
3. **Klasörü Tahmin Et...** ile bir klasördeki tüm görüntüleri toplu tahmin edin. Listeden bir satır seçince ayrıntısı görünür.
4. **Sonuçları Kaydet...** ile sonuçları CSV dosyasına yazın.

## Temel Özellikler

- 3 kategorili görüntü sınıflandırma, uygulama içinden model eğitimi
- Seçilen görüntünün `PictureBox` içinde gösterilmesi
- Güven skoru ve tüm sınıfların olasılık listesi
- %60 altındaki tahminlerde "model emin değil" uyarısı
- Klasör bazında toplu tahmin
- Sonuçları CSV olarak kaydetme

## Hata Yönetimi

| Durum | Davranış |
|---|---|
| Model henüz eğitilmemiş | Tahmin düğmeleri kapalı, durum çubuğunda yönlendirme |
| Model dosyası bozuk veya uyumsuz | Uyarı penceresi, yeniden eğitme önerisi |
| Görüntü bulunamadı veya bozuk | Uyarı penceresi; toplu tahminde satır "Okunamadı" olur, diğerleri devam eder |
| Veri seti klasörü yok veya ikiden az kategori | Eğitim başlamaz, açıklayıcı mesaj |
| CSV dosyası yazılamıyor (ör. Excel'de açık) | Uyarı penceresi |

## Ekran Görüntüleri

Tek görüntü tahmini:

![Tek görüntü tahmini](screenshots/ekran1.png)

Klasör bazında toplu tahmin (klasördeki bir bozuk dosya "okunamadı" olarak sayılıyor):

![Toplu tahmin](screenshots/ekran2.png)

## Bilinen Sınırlamalar / Geliştirme Notları

- Model yalnızca üç şekli tanır. Başka bir görüntü (ör. fotoğraf) verilirse yine bu üçünden birini seçer; güven uyarısı her zaman bunu yakalayamaz.
- Veri seti sentetik ve basit olduğu için %100 doğruluk gerçek fotoğraflarda aynı başarının alınacağı anlamına gelmez.
- Yeni kategori eklemek için `VeriSeti/Egitim` (ve isterseniz `Test`) altına yeni klasör ve görüntüler koyup modeli yeniden eğitmek gerekir.
- Eğitilmiş model dosyası yaklaşık 60 MB olduğu için depoya eklenmedi.
- Eğitim sürerken pencere kapatılamaz.
- Windows 11 ARM64 sanal makinede ve .NET SDK ile test edildi.
