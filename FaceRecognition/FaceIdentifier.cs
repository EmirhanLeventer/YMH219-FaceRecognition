using OpenCvSharp;
using OpenCvSharp.Face;

namespace FaceRecognition;

/// <summary>
/// Yüzün kime ait olduğunu tahmin eder.
/// OpenCV'nin LBPH (Local Binary Patterns Histograms) yüz tanıyıcısını kullanır:
/// her yüzün doku desenini çıkarır, kayıtlı örneklerle karşılaştırır.
/// </summary>
public class FaceIdentifier : IDisposable
{
    /// <summary>
    /// LBPH skoru bir "mesafe"dir: ne kadar küçükse yüz o kadar benzer.
    /// Bu değerden büyükse kişi "Bilinmiyor" sayılır.
    /// </summary>
    public const double UnknownThreshold = 80;

    public const string UnknownName = "Bilinmiyor";

    private LBPHFaceRecognizer? _recognizer;

    // LBPH isimle değil sayıyla çalışır: 0 → "Emirhan", 1 → "Ali" ...
    private readonly List<string> _names = new List<string>();

    public bool IsTrained => _recognizer != null;
    public int PersonCount => _names.Count;

    /// <summary>Verilen örneklerle modeli baştan eğitir. Örnek yoksa FaceAppException fırlatır.</summary>
    public void Train(List<(string Name, Mat Face)> samples)
    {
        if (samples.Count == 0)
            throw new FaceAppException("Eğitim için hiç yüz örneği yok. Önce isim yazıp \"Örnek Ekle\" ile örnek ekleyin.");

        _names.Clear();
        var labels = new List<int>();
        foreach (var sample in samples)
        {
            int label = _names.IndexOf(sample.Name);
            if (label < 0)
            {
                _names.Add(sample.Name);
                label = _names.Count - 1;
            }
            labels.Add(label);
        }

        _recognizer?.Dispose();
        _recognizer = LBPHFaceRecognizer.Create();
        _recognizer.Train(samples.Select(s => s.Face), labels);
    }

    /// <summary>
    /// Yüzün kime ait olduğunu ve skorunu döndürür.
    /// Skor eşikten büyükse isim "Bilinmiyor" olur.
    /// </summary>
    public (string Name, double Score) Predict(Mat face)
    {
        if (_recognizer == null)
            return (UnknownName, 0);

        _recognizer.Predict(face, out int label, out double distance);

        if (label < 0 || label >= _names.Count || distance > UnknownThreshold)
            return (UnknownName, distance);

        return (_names[label], distance);
    }

    public void Dispose()
    {
        _recognizer?.Dispose();
    }
}
