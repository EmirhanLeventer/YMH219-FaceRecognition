using OpenCvSharp;
using OpenCvSharp.Extensions;

namespace FaceRecognition;

/// <summary>
/// Ana pencere: solda kamera/resim görüntüsü, sağda yüz örneği ekleme ve model eğitimi.
/// Form yalnızca arayüzü yönetir; kamera işleri CameraSource sınıfındadır.
/// </summary>
public partial class MainForm : Form
{
    private readonly CameraSource _camera = new CameraSource();
    private FaceDetector? _detector;

    /// <summary>Ekranda gösterilen son kare (kameradan veya dosyadan), üzerine çizim yapılmamış hâli.</summary>
    private Mat? _currentFrame;

    /// <summary>Son karede bulunan yüzlerin dikdörtgenleri.</summary>
    private Rect[] _currentFaces = Array.Empty<Rect>();

    public MainForm()
    {
        InitializeComponent();

        FormClosing += (s, e) =>
        {
            cameraTimer.Stop();
            _camera.Dispose();
            _detector?.Dispose();
        };
        UpdateStatus();
    }

    /// <summary>Açılışta yüz algılama modeli yüklenir. Yoksa uygulama yine açılır, sadece yüz bulunamaz.</summary>
    private void MainForm_Load(object? sender, EventArgs e)
    {
        string cascadePath = Path.Combine(AppContext.BaseDirectory, "Data", "haarcascade_frontalface_default.xml");
        try
        {
            _detector = new FaceDetector(cascadePath);
        }
        catch (FaceAppException ex)
        {
            ShowError(ex.Message + "\n\nGörüntü gösterilir ama yüz algılama yapılamaz.");
        }
    }

    private void btnStartCamera_Click(object? sender, EventArgs e)
    {
        Cursor = Cursors.WaitCursor;   // kameranın açılması bir iki saniye sürebilir
        try
        {
            _camera.Open();
            cameraTimer.Start();
        }
        catch (FaceAppException ex)
        {
            ShowError(ex.Message);
        }
        finally
        {
            Cursor = Cursors.Default;
        }
        UpdateStatus();
    }

    private void btnStopCamera_Click(object? sender, EventArgs e)
    {
        cameraTimer.Stop();
        _camera.Close();
        UpdateStatus();
    }

    /// <summary>Kamera açıkken her 40 ms'de bir yeni kare okunup gösterilir.</summary>
    private void cameraTimer_Tick(object? sender, EventArgs e)
    {
        Mat? frame = _camera.ReadFrame();
        if (frame == null)
            return;   // bu karede görüntü gelmedi, sonraki Tick'te tekrar denenir

        ShowFrame(frame);
    }

    /// <summary>Bilgisayardan bir resim dosyası seçip gösterir. Kamera açıksa durdurulur.</summary>
    private void btnOpenImage_Click(object? sender, EventArgs e)
    {
        using var dialog = new OpenFileDialog();
        dialog.Filter = "Resim dosyaları (*.jpg;*.jpeg;*.png;*.bmp)|*.jpg;*.jpeg;*.png;*.bmp";

        if (dialog.ShowDialog() != DialogResult.OK)
            return;

        btnStopCamera_Click(sender, e);
        LoadImageFile(dialog.FileName);
    }

    private void LoadImageFile(string path)
    {
        Mat image = Cv2.ImRead(path);
        if (image.Empty())
        {
            image.Dispose();
            ShowError("Resim açılamadı. Dosya bozuk veya desteklenmeyen bir biçimde olabilir.");
            return;
        }

        ShowFrame(image);
        lblResult.Text = "Görüntü: " + Path.GetFileName(path) + "   |   " + lblResult.Text;
    }

    /// <summary>
    /// Karedeki yüzleri bulur, dikdörtgenlerini çizip PictureBox'ta gösterir.
    /// Bir önceki kare ve resim bellekten bırakılır.
    /// </summary>
    private void ShowFrame(Mat frame)
    {
        _currentFrame?.Dispose();
        _currentFrame = frame;
        _currentFaces = _detector != null ? _detector.Detect(frame) : Array.Empty<Rect>();

        Bitmap bitmap = BitmapConverter.ToBitmap(frame);   // OpenCV Mat → .NET Bitmap
        DrawFaces(bitmap);

        Image? oldImage = picView.Image;
        picView.Image = bitmap;
        oldImage?.Dispose();

        lblResult.Text = "Algılanan yüz: " + _currentFaces.Length;
    }

    /// <summary>
    /// Bulunan her yüzün etrafına dikdörtgen çizer.
    /// Çizim .NET Graphics ile yapılır çünkü OpenCV'nin yazı fontu Türkçe harfleri (ı, ş, ğ) gösteremez.
    /// </summary>
    private void DrawFaces(Bitmap bitmap)
    {
        using Graphics g = Graphics.FromImage(bitmap);
        int penWidth = Math.Max(2, bitmap.Width / 250);   // büyük resimlerde çizgi de kalın olsun
        using var pen = new Pen(Color.LimeGreen, penWidth);

        foreach (Rect face in _currentFaces)
            g.DrawRectangle(pen, face.X, face.Y, face.Width, face.Height);
    }

    /// <summary>Butonları ve durum etiketini kameranın durumuna göre ayarlar.</summary>
    private void UpdateStatus()
    {
        btnStartCamera.Enabled = !_camera.IsOpen;
        btnStopCamera.Enabled = _camera.IsOpen;

        if (_camera.IsOpen)
            ShowStatus("● KAMERA AÇIK", Color.ForestGreen);
        else
            ShowStatus("● KAMERA KAPALI", Color.DimGray);
    }

    private void ShowError(string text)
    {
        MessageBox.Show(text, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
    }

    /// <summary>Alttaki durum etiketini değiştirir.</summary>
    private void ShowStatus(string text, Color color)
    {
        lblStatus.Text = text;
        lblStatus.ForeColor = color;
    }
}
