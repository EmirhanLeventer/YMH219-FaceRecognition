using OpenCvSharp;

namespace FaceRecognition;

/// <summary>
/// Ekranda algılanan yüzleri ayrı bir klasöre resim olarak kaydeder:
/// %AppData%\YMH219-FaceRecognition\kaydedilen_yuzler\&lt;tarih_saat&gt;\yuz_1_Emirhan.png
/// </summary>
public static class FaceExporter
{
    public static string RootFolder { get; set; } = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "YMH219-FaceRecognition", "kaydedilen_yuzler");

    /// <summary>
    /// Her yüzü (biraz kenar payıyla) kesip kaydeder. labels boş değilse dosya adına isim eklenir.
    /// Kaydedilen klasörün yolunu döndürür.
    /// </summary>
    public static string Save(Mat frame, List<DetectedFace> faces, List<string> labels)
    {
        string folder = Path.Combine(RootFolder, DateTime.Now.ToString("yyyyMMdd_HHmmss"));
        Directory.CreateDirectory(folder);

        var imageArea = new Rect(0, 0, frame.Width, frame.Height);
        for (int i = 0; i < faces.Count; i++)
        {
            // Yüzün çevresinden %20 pay bırakılır ki saç/çene kesilmesin
            Rect box = faces[i].Box;
            int marginX = box.Width / 5, marginY = box.Height / 5;
            Rect area = new Rect(box.X - marginX, box.Y - marginY, box.Width + 2 * marginX, box.Height + 2 * marginY)
                        .Intersect(imageArea);

            string name = i < labels.Count ? "_" + MakeFileName(labels[i]) : "";
            string file = Path.Combine(folder, $"yuz_{i + 1}{name}.png");

            using Mat face = new Mat(frame, area);
            ImageFile.WritePng(file, face);
        }
        return folder;
    }

    /// <summary>"Emirhan %66" gibi bir etiketten dosya adına uygun kısım üretir.</summary>
    private static string MakeFileName(string label)
    {
        string name = label.Split('%')[0].Trim();
        foreach (char c in Path.GetInvalidFileNameChars())
            name = name.Replace(c, '_');
        return name.Replace(' ', '_');
    }
}
