using OpenCvSharp;
using OpenCvSharp.Dnn;

namespace FaceRecognition;

/// <summary>
/// Yüzün kime ait olduğunu tahmin eder. OpenCV'nin SFace derin öğrenme modelini kullanır
/// (Data/face_recognition_sface_2021dec_int8.onnx): her yüzden 128 sayılık bir "yüz parmak izi"
/// (özellik vektörü) çıkarır. İki parmak izi ne kadar benzerse aynı kişi olma ihtimali o kadar yüksektir.
/// </summary>
public class FaceIdentifier : IDisposable
{
    /// <summary>
    /// Benzerlik (kosinüs benzerliği) bu değerin altındaysa kişi "Bilinmiyor" sayılır.
    /// 0.363, OpenCV'nin SFace modeli için önerdiği eşiktir.
    /// </summary>
    public const double SamePersonThreshold = 0.363;

    public const string UnknownName = "Bilinmiyor";

    private readonly Net _net;

    // Eğitimden sonra: her örneğin parmak izi ve kime ait olduğu
    private readonly List<(string Name, float[] Feature)> _known = new List<(string, float[])>();

    public bool IsTrained => _known.Count > 0;
    public int PersonCount => _known.Select(k => k.Name).Distinct().Count();

    /// <summary>Model dosyası yoksa veya okunamazsa FaceAppException fırlatır.</summary>
    public FaceIdentifier(string modelPath)
    {
        if (!File.Exists(modelPath))
            throw new FaceAppException("Yüz tanıma model dosyası bulunamadı:\n" + modelPath);

        try
        {
            _net = CvDnn.ReadNetFromOnnx(OpenCvPath.Prepare(modelPath))   // Türkçe karakterli yollar için
                   ?? throw new FaceAppException("Yüz tanıma modeli okunamadı:\n" + modelPath);
        }
        catch (OpenCVException ex)
        {
            throw new FaceAppException("Yüz tanıma modeli okunamadı (dosya bozuk olabilir):\n" + modelPath, ex);
        }
    }

    /// <summary>Hizalanmış (112x112) bir yüzün parmak izini çıkarır; uzunluğu 1 olacak şekilde ölçekler.</summary>
    public float[] GetFeature(Mat alignedFace)
    {
        using Mat blob = CvDnn.BlobFromImage(alignedFace, 1, FaceDetector.AlignedSize, new Scalar(0, 0, 0), true, false);
        _net.SetInput(blob);
        using Mat output = _net.Forward();
        output.GetArray(out float[] feature);

        double length = Math.Sqrt(feature.Sum(v => v * v));
        for (int i = 0; i < feature.Length; i++)
            feature[i] = (float)(feature[i] / length);
        return feature;
    }

    /// <summary>Tüm örneklerin parmak izlerini çıkarıp saklar. Örnek yoksa FaceAppException fırlatır.</summary>
    public void Train(List<(string Name, Mat Face)> samples)
    {
        if (samples.Count == 0)
            throw new FaceAppException("Eğitim için hiç yüz örneği yok. Önce isim yazıp \"Örnek Ekle\" ile örnek ekleyin.");

        _known.Clear();
        foreach (var sample in samples)
            _known.Add((sample.Name, GetFeature(sample.Face)));
    }

    /// <summary>Modeli boşaltır (ör. tüm kişiler silindiğinde).</summary>
    public void Clear()
    {
        _known.Clear();
    }

    /// <summary>
    /// Yüzü kayıtlı tüm örneklerle karşılaştırır; en benzeyen kişiyi ve benzerliği (0-1) döndürür.
    /// Benzerlik eşiğin altındaysa isim "Bilinmiyor" olur.
    /// </summary>
    public (string Name, double Similarity) Predict(Mat alignedFace)
    {
        if (!IsTrained)
            return (UnknownName, 0);

        float[] feature = GetFeature(alignedFace);

        string bestName = UnknownName;
        double best = -1;
        foreach (var known in _known)
        {
            // Kosinüs benzerliği: iki vektör de uzunluğu 1 olduğundan çarpımların toplamı yeterli
            double similarity = 0;
            for (int i = 0; i < feature.Length; i++)
                similarity += feature[i] * known.Feature[i];

            if (similarity > best)
            {
                best = similarity;
                bestName = known.Name;
            }
        }

        if (best < SamePersonThreshold)
            return (UnknownName, Math.Max(0, best));

        return (bestName, best);
    }

    public void Dispose()
    {
        _net.Dispose();
    }
}
