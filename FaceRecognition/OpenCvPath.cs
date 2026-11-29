using System.Runtime.InteropServices;
using System.Text;

namespace FaceRecognition;

/// <summary>
/// OpenCV'nin C++ kısmı, yolunda Türkçe karakter (ör. "Ödevler") olan dosyaları açamaz.
/// Bu sınıf model dosyası için OpenCV'nin okuyabileceği bir yol bulur.
/// </summary>
public static class OpenCvPath
{
    [DllImport("kernel32.dll", CharSet = CharSet.Unicode)]
    private static extern uint GetShortPathName(string longPath, StringBuilder shortPath, uint bufferSize);

    /// <summary>
    /// 1) Yol zaten yalnızca İngilizce karakterlerdense aynen döner.
    /// 2) Değilse Windows'un kısa yol adı denenir (ör. C:\Users\...\DEVLER~1\...).
    /// 3) O da olmazsa dosya geçici klasöre kopyalanıp oradan okunur.
    /// Hiçbiri olmazsa FaceAppException fırlatır.
    /// </summary>
    public static string Prepare(string path)
    {
        if (IsAscii(path))
            return path;

        // Sadece klasör kısaltılır; dosya adı aynen kalır. Dosyanın kısa adı uzantıyı da kısaltır
        // (.onnx → .ONN) ve OpenCV modelin türünü uzantıdan anladığı için okuyamaz.
        string folder = Path.GetDirectoryName(path) ?? "";
        string fileName = Path.GetFileName(path);
        var shortFolder = new StringBuilder(1024);
        if (IsAscii(fileName) && GetShortPathName(folder, shortFolder, (uint)shortFolder.Capacity) > 0)
        {
            string shortPath = Path.Combine(shortFolder.ToString(), fileName);
            if (IsAscii(shortPath))
                return shortPath;
        }

        string tempFolder = Path.Combine(Path.GetTempPath(), "YMH219-FaceRecognition");
        string tempPath = Path.Combine(tempFolder, Path.GetFileName(path));
        if (IsAscii(tempPath))
        {
            Directory.CreateDirectory(tempFolder);
            File.Copy(path, tempPath, true);
            return tempPath;
        }

        throw new FaceAppException("Model dosyasının yolunda Türkçe/özel karakter var ve OpenCV bu dosyayı açamıyor:\n" +
                                   path + "\n\nProje klasörünü yalnızca İngilizce karakterli bir yere taşıyın (ör. C:\\Projeler).");
    }

    private static bool IsAscii(string text)
    {
        return text.All(c => c < 128);
    }
}
