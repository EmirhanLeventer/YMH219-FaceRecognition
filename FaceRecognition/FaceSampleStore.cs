using OpenCvSharp;

namespace FaceRecognition;

/// <summary>
/// Yüz örneklerini bilgisayarda bir klasörde saklar:
/// %AppData%\YMH219-FaceRecognition\ornekler\&lt;isim&gt;\&lt;zaman&gt;.png
/// Örnekler yalnızca bu bilgisayarda kalır, hiçbir yere gönderilmez.
/// </summary>
public class FaceSampleStore
{
    public string RootFolder { get; set; }

    public FaceSampleStore()
    {
        RootFolder = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "YMH219-FaceRecognition", "ornekler");
    }

    /// <summary>
    /// Bir yüz örneğini kişinin klasörüne kaydeder.
    /// İsim boşsa veya klasör adında kullanılamayan karakter varsa FaceAppException fırlatır.
    /// </summary>
    public void SaveSample(string name, Mat face)
    {
        name = name.Trim();
        if (name == "")
            throw new FaceAppException("Örnek eklemek için bir isim yazın.");
        if (name.IndexOfAny(Path.GetInvalidFileNameChars()) >= 0)
            throw new FaceAppException("İsimde \\ / : * ? \" < > | gibi karakterler kullanılamaz.");

        string folder = Path.Combine(RootFolder, name);
        Directory.CreateDirectory(folder);

        string file = Path.Combine(folder, DateTime.Now.ToString("yyyyMMdd_HHmmss_fff") + ".png");
        if (!Cv2.ImWrite(file, face))
            throw new FaceAppException("Örnek dosyaya yazılamadı:\n" + file);
    }

    /// <summary>Kayıtlı kişiler ve her birinin örnek sayısı (isme göre sıralı).</summary>
    public SortedDictionary<string, int> GetPeople()
    {
        var people = new SortedDictionary<string, int>();
        if (!Directory.Exists(RootFolder))
            return people;

        foreach (string folder in Directory.GetDirectories(RootFolder))
        {
            int count = Directory.GetFiles(folder, "*.png").Length;
            if (count > 0)
                people[Path.GetFileName(folder)] = count;
        }
        return people;
    }

    /// <summary>Tüm örnekleri (isim, gri yüz resmi) olarak yükler. Okunamayan dosyalar atlanır.</summary>
    public List<(string Name, Mat Face)> LoadAll()
    {
        var samples = new List<(string, Mat)>();
        if (!Directory.Exists(RootFolder))
            return samples;

        foreach (string folder in Directory.GetDirectories(RootFolder))
        {
            string name = Path.GetFileName(folder);
            foreach (string file in Directory.GetFiles(folder, "*.png"))
            {
                Mat face = Cv2.ImRead(file, ImreadModes.Grayscale);
                if (face.Empty())
                {
                    face.Dispose();
                    continue;
                }

                // Eski veya elle eklenmiş farklı boyuttaki resimler de standart boyuta getirilir
                if (face.Size() != FaceDetector.FaceSize)
                    Cv2.Resize(face, face, FaceDetector.FaceSize);

                samples.Add((name, face));
            }
        }
        return samples;
    }
}
