using OpenCvSharp;

namespace FaceRecognition;

/// <summary>
/// Bilgisayarın kamerasından görüntü okur (OpenCvSharp VideoCapture).
/// Form bilmez; kare okumayı form Timer ile çağırır.
/// </summary>
public class CameraSource : IDisposable
{
    private VideoCapture? _capture;

    public bool IsOpen => _capture != null && _capture.IsOpened();

    /// <summary>
    /// Kamerayı açar. Kamera yoksa veya başka bir program kullanıyorsa FaceAppException fırlatır.
    /// </summary>
    public void Open(int cameraIndex = 0)
    {
        if (IsOpen)
            return;

        // DSHOW: Windows'ta kameranın hızlı açılması için DirectShow arka ucu
        _capture = new VideoCapture(cameraIndex, VideoCaptureAPIs.DSHOW);

        if (!_capture.IsOpened())
        {
            _capture.Dispose();
            _capture = null;
            throw new FaceAppException("Kamera açılamadı. Bilgisayarda kamera olmayabilir, başka bir program " +
                                       "kullanıyor olabilir veya Windows kamera izni kapalı olabilir.");
        }
    }

    /// <summary>Kameradan sıradaki kareyi okur. Okunamazsa null döner.</summary>
    public Mat? ReadFrame()
    {
        if (_capture == null)
            return null;

        var frame = new Mat();
        if (!_capture.Read(frame) || frame.Empty())
        {
            frame.Dispose();
            return null;
        }

        Cv2.Flip(frame, frame, FlipMode.Y);   // ayna görüntüsü: sağa dönünce görüntü de sağa döner
        return frame;
    }

    public void Close()
    {
        _capture?.Release();
        _capture?.Dispose();
        _capture = null;
    }

    public void Dispose()
    {
        Close();
    }
}
