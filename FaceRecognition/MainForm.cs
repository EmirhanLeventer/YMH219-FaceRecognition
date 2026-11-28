namespace FaceRecognition;

/// <summary>
/// Ana pencere: solda kamera/resim görüntüsü, sağda yüz örneği ekleme ve model eğitimi.
/// </summary>
public partial class MainForm : Form
{
    public MainForm()
    {
        InitializeComponent();
        ShowStatus("● KAMERA KAPALI", Color.DimGray);
    }

    /// <summary>Alttaki durum etiketini değiştirir.</summary>
    private void ShowStatus(string text, Color color)
    {
        lblStatus.Text = text;
        lblStatus.ForeColor = color;
    }
}
