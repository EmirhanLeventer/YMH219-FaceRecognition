using OpenCvSharp;

namespace FaceRecognition;

/// <summary>
/// Görüntüdeki yüzleri bulur. OpenCV'nin hazır "Haar cascade" yüz modelini kullanır
/// (Data/haarcascade_frontalface_default.xml).
/// </summary>
public class FaceDetector : IDisposable
{
    /// <summary>Tanıma için her yüz bu boyuta küçültülür (tüm örnekler aynı boyutta olmalı).</summary>
    public static readonly OpenCvSharp.Size FaceSize = new OpenCvSharp.Size(100, 100);

    private readonly CascadeClassifier _cascade;

    /// <summary>Model dosyası yoksa veya okunamazsa FaceAppException fırlatır.</summary>
    public FaceDetector(string cascadePath)
    {
        if (!File.Exists(cascadePath))
            throw new FaceAppException("Yüz algılama model dosyası bulunamadı:\n" + cascadePath);

        _cascade = new CascadeClassifier(cascadePath);
        if (_cascade.Empty())
            throw new FaceAppException("Yüz algılama model dosyası okunamadı (bozuk olabilir):\n" + cascadePath);
    }

    /// <summary>Görüntüdeki tüm yüzlerin dikdörtgenlerini döndürür (birden fazla olabilir).</summary>
    public Rect[] Detect(Mat frame)
    {
        using Mat gray = ToGray(frame);

        // 1.1: her adımda görüntüyü %10 küçülterek farklı boyuttaki yüzleri arar
        // 5: bir yerin yüz sayılması için en az 5 komşu bulgu gerekir (yanlış algılamayı azaltır)
        // 60x60: bundan küçük yüzler yok sayılır
        return _cascade.DetectMultiScale(gray, 1.1, 5, HaarDetectionTypes.ScaleImage, new OpenCvSharp.Size(60, 60));
    }

    /// <summary>
    /// Yüz bölgesini kesip gri tonlamaya çevirir ve standart boyuta getirir.
    /// Örnek kaydederken ve tanırken aynı işlem yapılır.
    /// </summary>
    public static Mat CropFace(Mat frame, Rect face)
    {
        using Mat gray = ToGray(frame);
        using Mat region = new Mat(gray, face);
        var result = new Mat();
        Cv2.Resize(region, result, FaceSize);
        return result;
    }

    /// <summary>Renkli görüntüyü gri yapar ve ışık farklarını azaltır (histogram eşitleme).</summary>
    private static Mat ToGray(Mat frame)
    {
        var gray = new Mat();
        if (frame.Channels() == 1)
            frame.CopyTo(gray);
        else
            Cv2.CvtColor(frame, gray, ColorConversionCodes.BGR2GRAY);

        Cv2.EqualizeHist(gray, gray);
        return gray;
    }

    public void Dispose()
    {
        _cascade.Dispose();
    }
}
