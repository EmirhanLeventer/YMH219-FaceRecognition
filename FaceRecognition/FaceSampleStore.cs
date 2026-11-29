using OpenCvSharp;

namespace FaceRecognition;

/// <summary>
/// Yüz örneklerini bilgisayarda bir klasörde saklar:
/// %AppData%\YMH219-FaceRecognition\yuz_ornekleri\&lt;isim&gt;\&lt;zaman&gt;.png
/// Örnekler yalnızca bu bilgisayarda kalır, hiçbir yere gönderilmez.
/// </summary>
public class FaceSampleStore
{
    public string RootFolder { get; set; }

    public FaceSampleStore()
    {
        RootFolder = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "YMH219-FaceRecognition", "yuz_ornekleri");
    }

    /// <summary>
    /// Hizalanmış bir yüz örneğini kişinin klasörüne kaydeder.
    /// İsim boşsa veya klasör adında kullanılamayan karakter varsa FaceAppException fırlatır.
    /// </summary>
    public void SaveSample(string name, Mat alignedFace)
    {
        name = name.Trim();
        if (name == "")
            throw new FaceAppException("Örnek eklemek için bir isim yazın.");
        if (name.IndexOfAny(Path.GetInvalidFileNameChars()) >= 0)
            throw new FaceAppException("İsimde \\ / : * ? \" < > | gibi karakterler kullanılamaz.");

        string folder = Path.Combine(RootFolder, name);
        Directory.CreateDirectory(folder);

        string file = Path.Combine(folder, DateTime.Now.ToString("yyyyMMdd_HHmmss_fff") + ".png");
        if (!Cv2.ImWrite(file, alignedFace))
            throw new FaceAppException("Örnek dosyaya yazılamadı:\n" + file);
    }

    /// <summary>Bir kişinin tüm örneklerini (klasörünü) siler.</summary>
    public void DeletePerson(string name)
    {
        string folder = Path.Combine(RootFolder, name);
        if (Directory.Exists(folder))
            Directory.Delete(folder, true);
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

    /// <summary>Tüm örnekleri (isim, hizalanmış yüz resmi) olarak yükler. Okunamayan dosyalar atlanır.</summary>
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
                Mat face = Cv2.ImRead(file, ImreadModes.Color);
                if (face.Empty())
                {
                    face.Dispose();
                    continue;
                }

                // Elle eklenmiş farklı boyuttaki resimler de modelin beklediği boyuta getirilir
                if (face.Size() != FaceDetector.AlignedSize)
                    Cv2.Resize(face, face, FaceDetector.AlignedSize);

                samples.Add((name, face));
            }
        }
        return samples;
    }
}
