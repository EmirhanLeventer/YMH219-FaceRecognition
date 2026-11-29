using OpenCvSharp;

namespace FaceRecognition;

/// <summary>
/// Görüntüde bulunan tek bir yüz: kutusu, 5 yüz noktası ve algılama güveni.
/// </summary>
public class DetectedFace
{
    /// <summary>Yüzü çevreleyen dikdörtgen.</summary>
    public Rect Box { get; }

    /// <summary>Sağ göz, sol göz, burun ucu, ağzın sağ ve sol köşesi (hizalama için).</summary>
    public Point2f[] Landmarks { get; }

    /// <summary>Algılayıcının "bu bir yüz" deme güveni (0-1).</summary>
    public float Score { get; }

    public DetectedFace(Rect box, Point2f[] landmarks, float score)
    {
        Box = box;
        Landmarks = landmarks;
        Score = score;
    }
}
