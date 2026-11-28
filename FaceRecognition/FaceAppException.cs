namespace FaceRecognition;

/// <summary>
/// Kullanıcıya gösterilecek anlaşılır hata (kamera açılamadı, model dosyası yok vb.).
/// Form yalnızca bu türü yakalayıp mesajını gösterir.
/// </summary>
public class FaceAppException : Exception
{
    public FaceAppException(string message) : base(message)
    {
    }

    public FaceAppException(string message, Exception inner) : base(message, inner)
    {
    }
}
