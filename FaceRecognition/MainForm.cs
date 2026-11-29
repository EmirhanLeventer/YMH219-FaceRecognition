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
    private readonly FaceSampleStore _store = new FaceSampleStore();
    private FaceDetector? _detector;
    private FaceIdentifier? _identifier;

    /// <summary>Ekranda gösterilen son kare (kameradan veya dosyadan), üzerine çizim yapılmamış hâli.</summary>
    private Mat? _currentFrame;

    /// <summary>Son karede bulunan yüzler.</summary>
    private List<DetectedFace> _currentFaces = new List<DetectedFace>();

    /// <summary>Son karede tanınan yüzlerin etiketleri, ör: "Emirhan %66".</summary>
    private readonly List<string> _currentLabels = new List<string>();

    public MainForm()
    {
        InitializeComponent();

        FormClosing += (s, e) =>
        {
            cameraTimer.Stop();
            _camera.Dispose();
            _detector?.Dispose();
            _identifier?.Dispose();
        };
        UpdateStatus();
    }

    /// <summary>
    /// Açılışta algılama ve tanıma modelleri yüklenir. Bulunamazsa uygulama yine açılır,
    /// kullanıcıya hangi dosyanın eksik olduğu söylenir.
    /// </summary>
    private void MainForm_Load(object? sender, EventArgs e)
    {
        string dataFolder = Path.Combine(AppContext.BaseDirectory, "Data");

        try
        {
            _detector = new FaceDetector(Path.Combine(dataFolder, "face_detection_yunet_2023mar.onnx"));
        }
        catch (FaceAppException ex)
        {
            ShowError(ex.Message + "\n\nGörüntü gösterilir ama yüz algılama yapılamaz.");
        }

        try
        {
            _identifier = new FaceIdentifier(Path.Combine(dataFolder, "face_recognition_sface_2021dec_int8.onnx"));
        }
        catch (FaceAppException ex)
        {
            ShowError(ex.Message + "\n\nYüzler algılanır ama kime ait olduğu tahmin edilemez.");
        }

        // Daha önce eklenmiş örnekler varsa model açılışta otomatik eğitilir.
        RefreshPeople();
        if (lstPeople.Items.Count > 0)
            TrainModel(showMessage: false);
        UpdateStatus();
    }

    /// <summary>
    /// Ekrandaki en büyük yüzü (kameraya en yakın kişi) hizalayıp yazılan isimle örnek olarak kaydeder.
    /// Kaydedilen örnek, doğru yerin kaydedildiği görülsün diye küçük resim olarak gösterilir.
    /// </summary>
    private void btnAddSample_Click(object? sender, EventArgs e)
    {
        if (_currentFrame == null || _currentFaces.Count == 0)
        {
            ShowError("Ekranda yüz algılanmadı. Kamerayı açıp yüzünüz yeşil kutu içine alınınca tekrar deneyin.");
            return;
        }

        DetectedFace biggest = _currentFaces.OrderByDescending(f => f.Box.Width * f.Box.Height).First();
        using Mat aligned = FaceDetector.AlignFace(_currentFrame, biggest);

        try
        {
            _store.SaveSample(txtName.Text, aligned);
        }
        catch (FaceAppException ex)
        {
            ShowError(ex.Message);
            return;
        }

        Image? old = picLastSample.Image;
        picLastSample.Image = BitmapConverter.ToBitmap(aligned);
        old?.Dispose();

        RefreshPeople();
        lblModel.Text = "Model: yeni örnek eklendi, \"Modeli Eğit\"e basın";
    }

    /// <summary>Ekranda algılanan tüm yüzleri ayrı bir klasöre kaydeder ve klasörü açmayı önerir.</summary>
    private void btnSaveFaces_Click(object? sender, EventArgs e)
    {
        if (_currentFrame == null || _currentFaces.Count == 0)
        {
            ShowError("Kaydedilecek yüz yok. Önce kamerada veya seçilen resimde yüz algılanmalı.");
            return;
        }

        string folder;
        try
        {
            folder = FaceExporter.Save(_currentFrame, _currentFaces, _currentLabels);
        }
        catch (FaceAppException ex)
        {
            ShowError(ex.Message);
            return;
        }

        DialogResult answer = MessageBox.Show($"{_currentFaces.Count} yüz kaydedildi:\n{folder}\n\nKlasör açılsın mı?",
                                              "Yüzler kaydedildi", MessageBoxButtons.YesNo, MessageBoxIcon.Information);
        if (answer == DialogResult.Yes)
            System.Diagnostics.Process.Start("explorer.exe", folder);
    }

    private void btnTrain_Click(object? sender, EventArgs e)
    {
        TrainModel(showMessage: true);
    }

    /// <summary>Listede seçili kişinin tüm örneklerini (onay alarak) siler ve modeli yeniden eğitir.</summary>
    private void btnDeletePerson_Click(object? sender, EventArgs e)
    {
        if (lstPeople.SelectedItem is not PersonItem person)
        {
            MessageBox.Show("Silmek için listeden bir kişi seçin.", "Kişi seçilmedi",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        DialogResult answer = MessageBox.Show($"\"{person.Name}\" kişisinin {person.Count} örneği silinsin mi?",
                                              "Silme onayı", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
        if (answer != DialogResult.Yes)
            return;

        try
        {
            _store.DeletePerson(person.Name);
        }
        catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException)
        {
            ShowError("Örnekler silinemedi: " + ex.Message);
            return;
        }

        RefreshPeople();
        if (lstPeople.Items.Count > 0)
        {
            TrainModel(showMessage: false);
        }
        else
        {
            _identifier?.Clear();
            lblModel.Text = "Model: eğitilmedi";
        }
    }

    /// <summary>Kayıtlı tüm örneklerle modeli eğitir.</summary>
    private void TrainModel(bool showMessage)
    {
        if (_identifier == null)
        {
            if (showMessage)
                ShowError("Yüz tanıma modeli yüklenemediği için eğitim yapılamıyor.");
            return;
        }

        Cursor = Cursors.WaitCursor;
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
            Cursor = Cursors.Default;
        }
    }

    /// <summary>Sağdaki kişi listesini örnek klasöründen yeniden doldurur.</summary>
    private void RefreshPeople()
    {
        lstPeople.Items.Clear();
        foreach (var person in _store.GetPeople())
            lstPeople.Items.Add(new PersonItem(person.Key, person.Value));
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
        Mat? image = ImageFile.Read(path);
        if (image == null)
        {
            ShowError("Resim açılamadı. Dosya bozuk veya desteklenmeyen bir biçimde olabilir.");
            return;
        }

        ShowFrame(image);
        lblResult.Text = "Görüntü: " + Path.GetFileName(path) + "   |   " + lblResult.Text;
    }

    /// <summary>
    /// Karedeki yüzleri bulur, tanır, kutularını ve etiketlerini çizip PictureBox'ta gösterir.
    /// Bir önceki kare ve resim bellekten bırakılır.
    /// </summary>
    private void ShowFrame(Mat frame)
    {
        _currentFrame?.Dispose();
        _currentFrame = frame;
        _currentFaces = DetectFaces(frame);

        Bitmap bitmap = BitmapConverter.ToBitmap(frame);   // OpenCV Mat → .NET Bitmap
        DrawFaces(bitmap);

        Image? oldImage = picView.Image;
        picView.Image = bitmap;
        oldImage?.Dispose();

        lblResult.Text = "Algılanan yüz: " + _currentFaces.Count;
        if (_currentLabels.Count > 0)
            lblResult.Text += "   |   " + string.Join(", ", _currentLabels);
    }

    /// <summary>
    /// Yüzleri bulur. Algılama hata verirse (ör. model okunamadı) uygulama kapanmaz:
    /// hata bir kez gösterilir ve algılama kapatılır, görüntü göstermeye devam edilir.
    /// </summary>
    private List<DetectedFace> DetectFaces(Mat frame)
    {
        if (_detector == null)
            return new List<DetectedFace>();

        try
        {
            return _detector.Detect(frame);
        }
        catch (FaceAppException ex)
        {
            _detector.Dispose();
            _detector = null;
            cameraTimer.Stop();   // mesaj kutusu açıkken Timer yeni hata üretmesin
            ShowError(ex.Message + "\n\nGörüntü gösterilir ama yüz algılama yapılamaz.");
            if (_camera.IsOpen)
                cameraTimer.Start();
            return new List<DetectedFace>();
        }
    }

    /// <summary>
    /// Bulunan her yüzün etrafına kutu, model eğitildiyse üstüne isim ve benzerlik yüzdesi çizer.
    /// Çizim .NET Graphics ile yapılır çünkü OpenCV'nin yazı fontu Türkçe harfleri (ı, ş, ğ) gösteremez.
    /// </summary>
    private void DrawFaces(Bitmap bitmap)
    {
        using Graphics g = Graphics.FromImage(bitmap);
        int penWidth = Math.Max(2, bitmap.Width / 250);   // büyük resimlerde çizgi de kalın olsun
        using var font = new Font("Segoe UI", Math.Max(10, bitmap.Width / 50), FontStyle.Bold);

        _currentLabels.Clear();
        foreach (DetectedFace face in _currentFaces)
        {
            Color color = Color.LimeGreen;

            if (_identifier != null && _identifier.IsTrained)
            {
                // Tanıma: yüz hizalanıp modele sorulur, isim ve benzerlik kutunun üstüne yazılır
                using Mat aligned = FaceDetector.AlignFace(_currentFrame!, face);
                var (name, similarity) = _identifier.Predict(aligned);
                string label = $"{name} %{similarity * 100:0}";
                _currentLabels.Add(label);

                if (name == FaceIdentifier.UnknownName)
                    color = Color.OrangeRed;

                SizeF textSize = g.MeasureString(label, font);
                float textY = Math.Max(0, face.Box.Y - textSize.Height);
                using var back = new SolidBrush(color);
                g.FillRectangle(back, face.Box.X, textY, textSize.Width, textSize.Height);
                g.DrawString(label, font, Brushes.Black, face.Box.X, textY);
            }

            using var pen = new Pen(color, penWidth);
            g.DrawRectangle(pen, face.Box.X, face.Box.Y, face.Box.Width, face.Box.Height);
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

    /// <summary>Kişi listesindeki bir satır: isim ve örnek sayısı.</summary>
    private class PersonItem
    {
        public string Name { get; }
        public int Count { get; }

        public PersonItem(string name, int count)
        {
            Name = name;
            Count = count;
        }

        public override string ToString() => $"{Name} ({Count} örnek)";
    }
}
