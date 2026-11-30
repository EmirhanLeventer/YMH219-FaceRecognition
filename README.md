# YMH219 — OpenCV ile Yüz Algılama ve Tanıma

Nesne Tabanlı Programlama (YMH 219) dersi ek uygulama ödevi. **OpenCvSharp** kütüphanesi kullanılarak
kameradan veya seçilen resim dosyasından görüntü alınır, görüntüdeki yüzler bulunup dikdörtgenle işaretlenir ve
kullanıcının uygulama içinden eklediği küçük, yerel bir örnek kümesi üzerinde **temel yüz tanıma/etiketleme**
yapılır. Tanınan kişinin adı ve **benzerlik yüzdesi** yüzün üstünde gösterilir.

## Kapsam ve Güvenlik Sınırı

Bu çalışma **yalnızca ders kapsamında**, **yerel** ve **gönüllü** örneklerle yapılmıştır.
- Yüz örnekleri yalnızca bu bilgisayarda (`%AppData%\YMH219-FaceRecognition\`) saklanır; hiçbir yere gönderilmez
  ve depoya eklenmez.
- Kamera yalnızca kullanıcı **"Kamerayı Başlat"** dediğinde açılır ve durumu ekranda her zaman görünür.
- Kamuya açık alanlarda izinsiz kimlik takibi, gizli görüntü toplama veya uzaktan izleme amacıyla kullanılmamalıdır.
- Ekran görüntülerindeki kişiler görüntülerin paylaşılmasına izin vermiştir.

## Kullanılan Teknolojiler ve NuGet Paketleri

- **C# / .NET 8** (`net8.0-windows`), **Windows Forms**
- **[OpenCvSharp4.Windows](https://github.com/shimat/opencvsharp)** 4.14.0: OpenCV'nin .NET sarmalayıcısı (kamera, görüntü işleme, DNN)
- **OpenCvSharp4.Extensions** 4.14.0: OpenCV görüntüsünü `PictureBox`'ta göstermek için `Bitmap` dönüşümü
- Hazır OpenCV modelleri ([opencv_zoo](https://github.com/opencv/opencv_zoo), `FaceRecognition/Data/` klasöründe):
  - **YuNet** (`face_detection_yunet_2023mar.onnx`): yüz algılama + 5 yüz noktası (gözler, burun, ağız köşeleri)
  - **SFace** (`face_recognition_sface_2021dec_int8.onnx`): yüz tanıma için 128 boyutlu yüz özellik vektörü

## Temel Özellikler

- **Kamerayı Başlat / Durdur:** kamera görüntüsü `PictureBox`'ta canlı gösterilir
- **Görüntü Seç:** bilgisayardan bir resim (jpg, png, bmp) açılıp üzerinde işlem yapılır
- **Yüz algılama:** bulunan her yüz dikdörtgenle işaretlenir; **aynı karede birden fazla yüz** desteklenir
- **Yüz örneği ekleme ve eğitim ekranı:** isim yazılıp **Örnek Ekle** ile kameradaki/resimdeki yüz örnek olarak
  kaydedilir, **Modeli Eğit** ile tanıma modeli güncellenir; eklenen son örnek küçük resim olarak gösterilir
- **Tanıma:** yüzün üstünde tahmin edilen **isim** ve **benzerlik yüzdesi** yazar (ör. `Emirhan %67`);
  benzerlik eşiğin (%36) altındaysa **Bilinmiyor** yazar ve kutu kırmızı olur
- **Kayıtlı kişiler listesi** (örnek sayısıyla) ve **Seçili Kişiyi Sil**
- **Yüzleri Kaydet:** ekranda algılanan yüzler etiketleriyle birlikte ayrı bir klasöre kaydedilir
- Açılışta daha önce eklenmiş örnekler varsa model **otomatik eğitilir**
- **Hata yönetimi:** kamera yoksa veya açılamıyorsa, model dosyası bulunamazsa veya bozuksa, resim açılamazsa,
  örnek yokken eğitim istenirse uygulama kapanmaz, **anlaşılır bir hata mesajı** gösterilir

## Kurulum ve Çalıştırma

**Gereksinimler:** Windows 10/11, [.NET 8 SDK](https://dotnet.microsoft.com/download) ve tercihen bir kamera.

```bash
dotnet run --project FaceRecognition
```

Visual Studio 2022 ile: `FaceRecognition.sln` → **F5**. NuGet paketleri ilk derlemede otomatik indirilir;
model dosyaları depoda olduğu için ayrıca bir şey indirmek gerekmez.

**Kullanım:**
1. **Kamerayı Başlat**'a basın (veya **Görüntü Seç** ile bir resim açın). Yüzünüz yeşil kutu içine alınır.
2. **İsim** kutusuna adınızı yazın ve başınızı hafifçe çevirerek **Örnek Ekle**'ye 10–15 kez basın.
3. Başka bir gönüllü için aynı adımı tekrarlayın (veya kendi yüzünüzün farklı örnekleriyle devam edin).
4. **Modeli Eğit**'e basın. Artık yüzlerin üstünde isim ve benzerlik yüzdesi görünür.

## Ekran Görüntüleri

**Aynı karede iki kişinin algılanması ve tanınması**
![İki kişi](screenshots/1_iki_kisi_tanima.png)

**Model eğitimi (2 kişi, 9 örnek) ve tanıma sonucu**
![Model eğitimi](screenshots/2_model_egitimi.png)

## Proje Yapısı (Nesne Tabanlı Tasarım)

| Dosya | Sorumluluk |
|-------|------------|
| `CameraSource.cs` | Kamerayı açar/kapatır, kare okur (`VideoCapture`) |
| `FaceDetector.cs` | YuNet ile yüzleri bulur; yüzü 5 noktaya göre hizalayıp 112x112 keser |
| `DetectedFace.cs` | Bulunan bir yüz: kutu, 5 yüz noktası, algılama güveni |
| `FaceIdentifier.cs` | SFace ile yüz özellik vektörü çıkarır, eğitir, en benzeyen kişiyi ve benzerliği bulur |
| `FaceSampleStore.cs` | Yüz örneklerini kişi klasörlerinde saklar, listeler, siler |
| `FaceExporter.cs` | Algılanan yüzleri ayrı klasöre kaydeder |
| `ImageFile.cs` | Resim okuma/yazma (Türkçe karakterli klasörlerde de çalışır) |
| `OpenCvPath.cs` | Model dosyası için OpenCV'nin açabileceği yolu hazırlar |
| `FaceAppException.cs` | Kullanıcıya gösterilecek anlaşılır hata türü |
| `MainForm.cs` | Arayüz: Timer ile kamera döngüsü, çizim, butonlar, hata mesajları |

## Bilinen Sınırlamalar

- Yalnızca **Windows**'ta çalışır; varsayılan kamera (0 numaralı) kullanılır.
- Tanıma, örnek sayısı az olduğunda ve ışık/açı farklı olduğunda yanılabilir; kişi başına farklı açılardan
  10 veya daha fazla örnek önerilir. Benzerlik yüzdesi bir **olasılık değil**, iki yüz vektörünün benzerliğidir.
- Eşik (%36) sabittir; arayüzden değiştirilemez.
- Gözlük, şapka, maske gibi farklılıklar ve çok yandan çekilmiş yüzler tanıma başarısını düşürür.
- Örnekler sadece bu bilgisayarda saklanır; başka bir bilgisayarda örneklerin yeniden eklenmesi gerekir.

## Öğrenci

- **Ad Soyad:** Emirhan LEVENTER
- **Öğrenci No:** 250542004
