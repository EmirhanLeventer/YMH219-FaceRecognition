using OpenCvSharp;
using OpenCvSharp.Extensions;

namespace FaceRecognition;

/// <summary>
/// Ana pencere: solda kamera/resim görüntüsü, sağda yüz örneği ekleme ve model eğitimi.
/// Form yalnızca arayüzü yönetir; kamera CameraSource, algılama FaceDetector,
/// örnekler FaceSampleStore, tanıma FaceIdentifier sınıfındadır.
/// </summary>
public partial class MainForm : Form
{
    private readonly CameraSource _camera = new CameraSource();
    private FaceDetector? _detector;
    private readonly FaceSampleStore _store = new FaceSampleStore();
    private readonly FaceIdentifier _identifier = new FaceIdentifier();

    /// <summary>Ekranda gösterilen son kare (kameradan veya dosyadan), üzerine çizim yapılmamış hâli.</summary>
    private Mat? _currentFrame;

    /// <summary>Son karede bulunan yüzlerin dikdörtgenleri.</summary>
    private Rect[] _currentFaces = Array.Empty<Rect>();

    /// <summary>Son karede tanınan yüzlerin etiketleri, ör: "Emirhan (skor 42)".</summary>
    private readonly List<string> _currentLabels = new List<string>();

    public MainForm()
    {
        InitializeComponent();

        FormClosing += (s, e) =>
        {
            cameraTimer.Stop();
            _camera.Dispose();
            _detector?.Dispose();
            _identifier.Dispose();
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

        // Daha önce eklenmiş örnekler varsa model açılışta otomatik eğitilir.
        RefreshPeople();
        if (lstPeople.Items.Count > 0)
            TrainModel(showMessage: false);
    }

    /// <summary>
    /// Ekrandaki en büyük yüzü (kameraya en yakın kişi) yazılan isimle örnek olarak kaydeder.
    /// </summary>
    private void btnAddSample_Click(object? sender, EventArgs e)
    {
        if (_currentFrame == null || _currentFaces.Length == 0)
        {
            ShowError("Ekranda yüz algılanmadı. Kamerayı açıp yüzünüz yeşil kutu içine alınınca tekrar deneyin.");
            return;
        }

        Rect biggest = _currentFaces.OrderByDescending(r => r.Width * r.Height).First();
        using Mat face = FaceDetector.CropFace(_currentFrame, biggest);

        try
        {
            _store.SaveSample(txtName.Text, face);
        }
        catch (FaceAppException ex)
        {
            ShowError(ex.Message);
            return;
        }

        RefreshPeople();
        lblModel.Text = "Model: yeni örnek eklendi, \"Modeli Eğit\"e basın";
    }

    private void btnTrain_Click(object? sender, EventArgs e)
    {
        TrainModel(showMessage: true);
    }

    /// <summary>Kayıtlı tüm örneklerle modeli eğitir.</summary>
    private void TrainModel(bool showMessage)
    {
        List<(string Name, Mat Face)> samples = _store.LoadAll();
        try
        {
            _identifier.Train(samples);
            lblModel.Text = $"Model: eğitildi ({_identifier.PersonCount} kişi, {samples.Count} örnek)";
            if (showMessage)
                MessageBox.Show(lblModel.Text, "Eğitim tamam", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        catch (FaceAppException ex)
        {
            if (showMessage)
                ShowError(ex.Message);
        }
        finally
        {
            foreach (var sample in samples)
                sample.Face.Dispose();
        }
    }

    /// <summary>Sağdaki kişi listesini örnek klasöründen yeniden doldurur.</summary>
    private void RefreshPeople()
    {
        lstPeople.Items.Clear();
        foreach (var person in _store.GetPeople())
            lstPeople.Items.Add($"{person.Key} ({person.Value} örnek)");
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
        if (_identifier.IsTrained && _currentFaces.Length > 0)
            lblResult.Text += "   |   " + string.Join(", ", _currentLabels);
    }

    /// <summary>
    /// Bulunan her yüzün etrafına dikdörtgen çizer.
    /// Çizim .NET Graphics ile yapılır çünkü OpenCV'nin yazı fontu Türkçe harfleri (ı, ş, ğ) gösteremez.
    /// </summary>
    private void DrawFaces(Bitmap bitmap)
    {
        using Graphics g = Graphics.FromImage(bitmap);
        int penWidth = Math.Max(2, bitmap.Width / 250);   // büyük resimlerde çizgi de kalın olsun
        using var font = new Font("Segoe UI", Math.Max(10, bitmap.Width / 50), FontStyle.Bold);

        _currentLabels.Clear();
        foreach (Rect face in _currentFaces)
        {
            Color color = Color.LimeGreen;

            if (_identifier.IsTrained)
            {
                // Tanıma: yüz kesilip modele sorulur, etiket ve skor kutunun üstüne yazılır
                using Mat crop = FaceDetector.CropFace(_currentFrame!, face);
                var (name, score) = _identifier.Predict(crop);
                string label = $"{name} (skor {score:0})";
                _currentLabels.Add(label);

                if (name == FaceIdentifier.UnknownName)
                    color = Color.OrangeRed;

                SizeF textSize = g.MeasureString(label, font);
                float textY = Math.Max(0, face.Y - textSize.Height);
                using var back = new SolidBrush(color);
                g.FillRectangle(back, face.X, textY, textSize.Width, textSize.Height);
                g.DrawString(label, font, Brushes.Black, face.X, textY);
            }

            using var pen = new Pen(color, penWidth);
            g.DrawRectangle(pen, face.X, face.Y, face.Width, face.Height);
        }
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
