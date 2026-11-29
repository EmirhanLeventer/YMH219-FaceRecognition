using OpenCvSharp;

namespace FaceRecognition;

/// <summary>
/// Resim dosyası okuma/yazma. Dosya işlemini .NET yapar, OpenCV sadece resmi çözer/kodlar;
/// böylece yolunda Türkçe karakter (ör. "Ödevler", "Ayşe") olan dosyalar da sorunsuz açılır.
/// </summary>
public static class ImageFile
{
    /// <summary>Resmi okur. Dosya yoksa, okunamıyorsa veya resim değilse null döner.</summary>
    public static Mat? Read(string path, ImreadModes mode = ImreadModes.Color)
    {
        try
        {
            byte[] bytes = File.ReadAllBytes(path);
            Mat image = Cv2.ImDecode(bytes, mode);
            if (image.Empty())
            {
                image.Dispose();
                return null;
            }
            return image;
        }
        catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException || ex is OpenCVException)
        {
            return null;
        }
    }

    /// <summary>Resmi PNG olarak yazar. Yazılamazsa FaceAppException fırlatır.</summary>
    public static void WritePng(string path, Mat image)
    {
        try
        {
            Cv2.ImEncode(".png", image, out byte[] bytes);
            File.WriteAllBytes(path, bytes);
        }
        catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException || ex is OpenCVException)
        {
            throw new FaceAppException("Resim dosyaya yazılamadı:\n" + path + "\n\n" + ex.Message, ex);
        }
    }
}
