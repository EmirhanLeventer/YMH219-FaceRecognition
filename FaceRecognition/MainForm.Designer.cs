namespace FaceRecognition;

partial class MainForm
{
    /// <summary>
    ///  Required designer variable.
    /// </summary>
    private System.ComponentModel.IContainer components = null;

    /// <summary>
    ///  Clean up any resources being used.
    /// </summary>
    /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
        {
            components.Dispose();
        }
        base.Dispose(disposing);
    }

    #region Windows Form Designer generated code

    /// <summary>
    ///  Required method for Designer support - do not modify
    ///  the contents of this method with the code editor.
    /// </summary>
    private void InitializeComponent()
    {
        components = new System.ComponentModel.Container();
        picView = new PictureBox();
        btnStartCamera = new Button();
        btnStopCamera = new Button();
        btnOpenImage = new Button();
        btnSaveFaces = new Button();
        lblStatus = new Label();
        lblResult = new Label();
        grpSamples = new GroupBox();
        lblName = new Label();
        txtName = new TextBox();
        btnAddSample = new Button();
        btnTrain = new Button();
        lblInfo = new Label();
        lblPeople = new Label();
        lstPeople = new ListBox();
        lblModel = new Label();
        btnDeletePerson = new Button();
        lblLastSample = new Label();
        picLastSample = new PictureBox();
        cameraTimer = new System.Windows.Forms.Timer(components);
        ((System.ComponentModel.ISupportInitialize)picView).BeginInit();
        ((System.ComponentModel.ISupportInitialize)picLastSample).BeginInit();
        grpSamples.SuspendLayout();
        SuspendLayout();
        //
        // picView
        //
        picView.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        picView.BackColor = Color.FromArgb(40, 40, 40);
        picView.BorderStyle = BorderStyle.FixedSingle;
        picView.Location = new Point(12, 12);
        picView.Name = "picView";
        picView.Size = new Size(640, 480);
        picView.SizeMode = PictureBoxSizeMode.Zoom;
        picView.TabIndex = 0;
        picView.TabStop = false;
        //
        // btnStartCamera
        //
        btnStartCamera.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
        btnStartCamera.Location = new Point(12, 502);
        btnStartCamera.Name = "btnStartCamera";
        btnStartCamera.Size = new Size(130, 30);
        btnStartCamera.TabIndex = 1;
        btnStartCamera.Text = "Kamerayı Başlat";
        btnStartCamera.UseVisualStyleBackColor = true;
        btnStartCamera.Click += btnStartCamera_Click;
        //
        // btnStopCamera
        //
        btnStopCamera.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
        btnStopCamera.Location = new Point(148, 502);
        btnStopCamera.Name = "btnStopCamera";
        btnStopCamera.Size = new Size(130, 30);
        btnStopCamera.TabIndex = 2;
        btnStopCamera.Text = "Kamerayı Durdur";
        btnStopCamera.UseVisualStyleBackColor = true;
        btnStopCamera.Click += btnStopCamera_Click;
        //
        // btnOpenImage
        //
        btnOpenImage.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
        btnOpenImage.Location = new Point(284, 502);
        btnOpenImage.Name = "btnOpenImage";
        btnOpenImage.Size = new Size(130, 30);
        btnOpenImage.TabIndex = 3;
        btnOpenImage.Text = "Görüntü Seç...";
        btnOpenImage.UseVisualStyleBackColor = true;
        btnOpenImage.Click += btnOpenImage_Click;
        //
        // btnSaveFaces
        //
        btnSaveFaces.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
        btnSaveFaces.Location = new Point(420, 502);
        btnSaveFaces.Name = "btnSaveFaces";
        btnSaveFaces.Size = new Size(130, 30);
        btnSaveFaces.TabIndex = 5;
        btnSaveFaces.Text = "Yüzleri Kaydet";
        btnSaveFaces.UseVisualStyleBackColor = true;
        btnSaveFaces.Click += btnSaveFaces_Click;
        //
        // lblStatus
        //
        lblStatus.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
        lblStatus.AutoSize = true;
        lblStatus.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        lblStatus.Location = new Point(12, 542);
        lblStatus.Name = "lblStatus";
        lblStatus.Text = "● KAMERA KAPALI";
        //
        // lblResult
        //
        lblResult.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
        lblResult.AutoSize = true;
        lblResult.Location = new Point(12, 570);
        lblResult.Name = "lblResult";
        lblResult.Text = "Algılanan yüz: -";
        //
        // grpSamples
        //
        grpSamples.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Right;
        grpSamples.Controls.Add(lblName);
        grpSamples.Controls.Add(txtName);
        grpSamples.Controls.Add(btnAddSample);
        grpSamples.Controls.Add(btnTrain);
        grpSamples.Controls.Add(lblInfo);
        grpSamples.Controls.Add(lblPeople);
        grpSamples.Controls.Add(lstPeople);
        grpSamples.Controls.Add(btnDeletePerson);
        grpSamples.Controls.Add(lblLastSample);
        grpSamples.Controls.Add(picLastSample);
        grpSamples.Controls.Add(lblModel);
        grpSamples.Location = new Point(668, 12);
        grpSamples.Name = "grpSamples";
        grpSamples.Size = new Size(300, 520);
        grpSamples.TabIndex = 4;
        grpSamples.TabStop = false;
        grpSamples.Text = "Yüz Örneği Ekle ve Eğit";
        //
        // lblName
        //
        lblName.AutoSize = true;
        lblName.Location = new Point(12, 30);
        lblName.Name = "lblName";
        lblName.Text = "İsim:";
        //
        // txtName
        //
        txtName.Location = new Point(56, 27);
        txtName.MaxLength = 30;
        txtName.Name = "txtName";
        txtName.Size = new Size(232, 23);
        txtName.TabIndex = 0;
        //
        // btnAddSample
        //
        btnAddSample.Location = new Point(12, 60);
        btnAddSample.Name = "btnAddSample";
        btnAddSample.Size = new Size(134, 30);
        btnAddSample.TabIndex = 1;
        btnAddSample.Text = "Örnek Ekle";
        btnAddSample.UseVisualStyleBackColor = true;
        btnAddSample.Click += btnAddSample_Click;
        //
        // btnTrain
        //
        btnTrain.Location = new Point(154, 60);
        btnTrain.Name = "btnTrain";
        btnTrain.Size = new Size(134, 30);
        btnTrain.TabIndex = 2;
        btnTrain.Text = "Modeli Eğit";
        btnTrain.UseVisualStyleBackColor = true;
        btnTrain.Click += btnTrain_Click;
        //
        // lblInfo
        //
        lblInfo.ForeColor = Color.DimGray;
        lblInfo.Location = new Point(12, 98);
        lblInfo.Name = "lblInfo";
        lblInfo.Size = new Size(276, 66);
        lblInfo.Text = "Kameraya bakın, isminizi yazıp \"Örnek Ekle\"ye basın. Kişi başına farklı açılardan 10 veya daha fazla örnek önerilir. Yüzün üstünde isim ve benzerlik yüzdesi görünür.";
        //
        // lblPeople
        //
        lblPeople.AutoSize = true;
        lblPeople.Location = new Point(12, 168);
        lblPeople.Name = "lblPeople";
        lblPeople.Text = "Kayıtlı kişiler (örnek sayısı):";
        //
        // lstPeople
        //
        lstPeople.Anchor = AnchorStyles.Top | AnchorStyles.Left;
        lstPeople.IntegralHeight = false;
        lstPeople.Location = new Point(12, 188);
        lstPeople.Name = "lstPeople";
        lstPeople.Size = new Size(276, 150);
        lstPeople.TabIndex = 3;
        //
        // btnDeletePerson
        //
        btnDeletePerson.Location = new Point(12, 344);
        btnDeletePerson.Name = "btnDeletePerson";
        btnDeletePerson.Size = new Size(134, 28);
        btnDeletePerson.TabIndex = 4;
        btnDeletePerson.Text = "Seçili Kişiyi Sil";
        btnDeletePerson.UseVisualStyleBackColor = true;
        btnDeletePerson.Click += btnDeletePerson_Click;
        //
        // lblLastSample
        //
        lblLastSample.AutoSize = true;
        lblLastSample.Location = new Point(12, 384);
        lblLastSample.Name = "lblLastSample";
        lblLastSample.Text = "Son eklenen örnek:";
        //
        // picLastSample
        //
        picLastSample.BackColor = Color.FromArgb(40, 40, 40);
        picLastSample.BorderStyle = BorderStyle.FixedSingle;
        picLastSample.Location = new Point(130, 384);
        picLastSample.Name = "picLastSample";
        picLastSample.Size = new Size(90, 90);
        picLastSample.SizeMode = PictureBoxSizeMode.Zoom;
        picLastSample.TabStop = false;
        //
        // lblModel
        //
        lblModel.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
        lblModel.AutoSize = true;
        lblModel.Location = new Point(12, 486);
        lblModel.Name = "lblModel";
        lblModel.Text = "Model: eğitilmedi";
        //
        // cameraTimer
        //
        cameraTimer.Interval = 40;   // saniyede ~25 kare
        cameraTimer.Tick += cameraTimer_Tick;
        //
        // MainForm
        //
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(980, 596);
        Controls.Add(picView);
        Controls.Add(btnStartCamera);
        Controls.Add(btnStopCamera);
        Controls.Add(btnOpenImage);
        Controls.Add(btnSaveFaces);
        Controls.Add(lblStatus);
        Controls.Add(lblResult);
        Controls.Add(grpSamples);
        MinimumSize = new Size(900, 560);
        Name = "MainForm";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Yüz Algılama ve Tanıma";
        Load += MainForm_Load;
        ((System.ComponentModel.ISupportInitialize)picView).EndInit();
        ((System.ComponentModel.ISupportInitialize)picLastSample).EndInit();
        grpSamples.ResumeLayout(false);
        grpSamples.PerformLayout();
        ResumeLayout(false);
        PerformLayout();
    }

    #endregion

    private PictureBox picView;
    private Button btnStartCamera;
    private Button btnStopCamera;
    private Button btnOpenImage;
    private Button btnSaveFaces;
    private Label lblStatus;
    private Label lblResult;
    private GroupBox grpSamples;
    private Label lblName;
    private TextBox txtName;
    private Button btnAddSample;
    private Button btnTrain;
    private Label lblInfo;
    private Label lblPeople;
    private ListBox lstPeople;
    private Label lblModel;
    private Button btnDeletePerson;
    private Label lblLastSample;
    private PictureBox picLastSample;
    private System.Windows.Forms.Timer cameraTimer;
}
