using OpenCvSharp;
using OpenCvSharp.Dnn;

namespace FaceRecognition;

/// <summary>
/// Görüntüdeki yüzleri bulur. OpenCV'nin YuNet derin öğrenme modelini kullanır
/// (Data/face_detection_yunet_2023mar.onnx). Açılı yüzleri de bulur, her yüz için
/// 5 yüz noktası (gözler, burun, ağız köşeleri) verir.
/// </summary>
public class FaceDetector : IDisposable
{
    /// <summary>Tanıma modelinin beklediği hizalanmış yüz boyutu.</summary>
    public static readonly OpenCvSharp.Size AlignedSize = new OpenCvSharp.Size(112, 112);

    /// <summary>Büyük resimler bu boyuta küçültülerek aranır (hız için).</summary>
    private const int MaxSide = 960;

    /// <summary>Bundan düşük güvenle bulunan "yüzler" yok sayılır (yanlış algılamayı azaltır).</summary>
    private const float ScoreThreshold = 0.8f;

    // Hizalanmış 112x112 yüzde gözlerin, burnun ve ağız köşelerinin olması gereken yerler
    // (OpenCV yüz tanıma modelinin standart şablonu).
    private static readonly Point2f[] Template =
    {
        new Point2f(38.2946f, 51.6963f), new Point2f(73.5318f, 51.5014f), new Point2f(56.0252f, 71.7366f),
        new Point2f(41.5493f, 92.3655f), new Point2f(70.7299f, 92.2041f)
    };

    private readonly string _modelPath;
    private FaceDetectorYN? _detector;
    private OpenCvSharp.Size _detectorSize;

    /// <summary>Model dosyası yoksa FaceAppException fırlatır.</summary>
    public FaceDetector(string modelPath)
    {
        if (!File.Exists(modelPath))
            throw new FaceAppException("Yüz algılama model dosyası bulunamadı:\n" + modelPath);

        _modelPath = OpenCvPath.Prepare(modelPath);   // Türkçe karakterli yollar için
    }

    /// <summary>Görüntüdeki tüm yüzleri döndürür (birden fazla olabilir).</summary>
    public List<DetectedFace> Detect(Mat frame)
    {
        // Büyük resimleri küçült; bulunan koordinatlar sonra aynı oranda büyütülür.
        double scale = Math.Min(1.0, (double)MaxSide / Math.Max(frame.Width, frame.Height));
        using Mat small = new Mat();
        Cv2.Resize(frame, small, new OpenCvSharp.Size(), scale, scale);

        // YuNet sabit bir giriş boyutuyla oluşturulur; resim boyutu değişince yeniden oluşturulur.
        if (_detector == null || _detectorSize != small.Size())
        {
            _detector?.Dispose();
            try
            {
                _detector = FaceDetectorYN.Create(_modelPath, "", small.Size(), ScoreThreshold, 0.3f, 5000,
                                                  Backend.DEFAULT, Target.CPU);
            }
            catch (OpenCVException ex)
            {
                _detector = null;
                throw new FaceAppException("Yüz algılama modeli yüklenemedi (dosya bozuk olabilir).", ex);
            }
            _detectorSize = small.Size();
        }

        using Mat result = new Mat();
        _detector.Detect(small, result);

        // Her satır bir yüz: x, y, genişlik, yükseklik, 5 nokta (x,y), güven = 15 sayı
        var faces = new List<DetectedFace>();
        int rows = result.Rows;
        for (int i = 0; i < rows; i++)
        {
            float Get(int col) => result.At<float>(i, col) / (col == 14 ? 1f : (float)scale);

            var box = new Rect((int)Get(0), (int)Get(1), (int)Get(2), (int)Get(3));
            box = box.Intersect(new Rect(0, 0, frame.Width, frame.Height));   // resmin dışına taşmasın
            if (box.Width <= 0 || box.Height <= 0)
                continue;

            var landmarks = new Point2f[5];
            for (int k = 0; k < 5; k++)
                landmarks[k] = new Point2f(Get(4 + 2 * k), Get(5 + 2 * k));

            faces.Add(new DetectedFace(box, landmarks, result.At<float>(i, 14)));
        }
        return faces;
    }

    /// <summary>
    /// Yüzü, gözler ve ağız şablondaki yerlere gelecek şekilde döndürüp ölçekler ve 112x112 keser.
    /// Böylece başı eğik veya uzak çekilmiş yüzler de aynı biçimde karşılaştırılır.
    /// </summary>
    public static Mat AlignFace(Mat frame, DetectedFace face)
    {
        var aligned = new Mat();
        using Mat? transform = Cv2.EstimateAffinePartial2D(InputArray.Create(face.Landmarks), InputArray.Create(Template));

        if (transform == null || transform.Empty())
        {
            // Noktalardan dönüşüm hesaplanamazsa (çok nadir) yüz kutusu kesilip boyutlandırılır
            using Mat region = new Mat(frame, face.Box);
            Cv2.Resize(region, aligned, AlignedSize);
            return aligned;
        }

        Cv2.WarpAffine(frame, aligned, transform, AlignedSize);
        return aligned;
    }

    public void Dispose()
    {
        _detector?.Dispose();
    }
}
