using SahneO.Models;

namespace SahneO.Views;

public class AddPlayView : Form
{
    public Play? NewPlay { get; private set; }
    private string _selectedPosterPath = "";

    private readonly TextBox _txtTitle;
    private readonly ComboBox _cmbGenre;
    private readonly NumericUpDown _numDuration;
    private readonly ComboBox _cmbAgeLimit;
    private readonly TextBox _txtDescription;
    private readonly PictureBox _picPosterPreview;
    private readonly Label _lblPosterInfo;

    public AddPlayView()
    {
        Ui.Style(this);
        Text = "SahneO | Yeni Oyun Ekle";
        ClientSize = new Size(680, 640);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        StartPosition = FormStartPosition.CenterParent;

        var header = Ui.Header("Yeni Oyun Ekle", "Sahneye koyulacak yeni tiyatro oyununun bilgilerini ve afişini girin.");
        Controls.Add(header);

        var content = new Panel
        {
            Dock = DockStyle.Fill,
            BackColor = Color.White,
            Padding = new Padding(30, 20, 30, 20),
            AutoScroll = true
        };
        Controls.Add(content);
        content.BringToFront();

        int y = 15;

        // Oyun Başlığı
        var lblTitle = Ui.Label("Oyun Adı *", 10, true);
        lblTitle.Location = new Point(30, y);
        content.Controls.Add(lblTitle);
        y += 26;

        _txtTitle = Ui.TextBox();
        _txtTitle.Location = new Point(30, y);
        _txtTitle.Width = 600;
        content.Controls.Add(_txtTitle);
        y += 44;

        // Tür, Süre ve Yaş Sınırı (yan yana 3 sütun)
        var lblGenre = Ui.Label("Kategori / Tür *", 10, true);
        lblGenre.Location = new Point(30, y);
        content.Controls.Add(lblGenre);

        var lblDuration = Ui.Label("Süre (Dakika) *", 10, true);
        lblDuration.Location = new Point(245, y);
        content.Controls.Add(lblDuration);

        var lblAge = Ui.Label("Yaş Sınırı *", 10, true);
        lblAge.Location = new Point(445, y);
        content.Controls.Add(lblAge);
        y += 26;

        _cmbGenre = new ComboBox
        {
            DropDownStyle = ComboBoxStyle.DropDownList,
            Font = new Font("Segoe UI", 10.5f),
            Location = new Point(30, y),
            Width = 195
        };
        _cmbGenre.Items.AddRange(new object[] {
            "Dram", "Komedi", "Müzikal Komedi", "Trajedi",
            "Gerilim / Psikolojik", "Klasik Eserler / Uyarlama",
            "Doğaçlama Tiyatro", "Aile"
        });
        _cmbGenre.SelectedIndex = 0;
        content.Controls.Add(_cmbGenre);

        _numDuration = new NumericUpDown
        {
            Font = new Font("Segoe UI", 10.5f),
            Location = new Point(245, y),
            Width = 180,
            Minimum = 15,
            Maximum = 360,
            Value = 90
        };
        content.Controls.Add(_numDuration);

        _cmbAgeLimit = new ComboBox
        {
            DropDownStyle = ComboBoxStyle.DropDownList,
            Font = new Font("Segoe UI", 10.5f),
            Location = new Point(445, y),
            Width = 185
        };
        _cmbAgeLimit.Items.AddRange(new object[] { "Genel", "7+", "13+", "16+", "18+" });
        _cmbAgeLimit.SelectedIndex = 0;
        content.Controls.Add(_cmbAgeLimit);
        y += 44;

        // Afiş Seçimi
        var lblPoster = Ui.Label("Oyun Afişi (Görsel)", 10, true);
        lblPoster.Location = new Point(30, y);
        content.Controls.Add(lblPoster);
        y += 26;

        _picPosterPreview = new PictureBox
        {
            Location = new Point(30, y),
            Size = new Size(110, 140),
            BorderStyle = BorderStyle.FixedSingle,
            SizeMode = PictureBoxSizeMode.Zoom,
            BackColor = Color.FromArgb(246, 250, 244)
        };
        content.Controls.Add(_picPosterPreview);

        var btnChoosePoster = Ui.Button("📁  Afiş Seç...");
        btnChoosePoster.BackColor = Ui.Pale;
        btnChoosePoster.ForeColor = Ui.Dark;
        btnChoosePoster.Location = new Point(155, y + 10);
        btnChoosePoster.Click += (s, e) => ChoosePoster();
        content.Controls.Add(btnChoosePoster);

        _lblPosterInfo = new Label
        {
            Text = "Henüz afiş seçilmedi.\n(JPG, PNG, JPEG önerilir)",
            Font = new Font("Segoe UI", 9f),
            ForeColor = Ui.Muted,
            Location = new Point(155, y + 55),
            AutoSize = true
        };
        content.Controls.Add(_lblPosterInfo);
        y += 150;

        // Oyun Açıklaması
        var lblDesc = Ui.Label("Oyun Açıklaması *", 10, true);
        lblDesc.Location = new Point(30, y);
        content.Controls.Add(lblDesc);
        y += 26;

        _txtDescription = new TextBox
        {
            Multiline = true,
            Font = new Font("Segoe UI", 10f),
            Location = new Point(30, y),
            Size = new Size(600, 100),
            ScrollBars = ScrollBars.Vertical
        };
        content.Controls.Add(_txtDescription);
        y += 115;

        // Butonlar Panel
        var bottomPanel = new Panel { Dock = DockStyle.Bottom, Height = 64, BackColor = Color.FromArgb(246, 250, 244), Padding = new Padding(20, 12, 20, 12) };
        bottomPanel.Controls.Add(new Label { Height = 1, Dock = DockStyle.Top, BackColor = Color.FromArgb(220, 230, 215) });

        var btnSave = Ui.Button("✔  Oyunu Kaydet");
        btnSave.BackColor = Ui.Green;
        btnSave.ForeColor = Color.White;
        btnSave.Location = new Point(bottomPanel.Width - 170, 14);
        btnSave.Height = 38;
        btnSave.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        btnSave.Click += (s, e) => SavePlay();
        bottomPanel.Controls.Add(btnSave);

        var btnCancel = Ui.Button("İptal");
        btnCancel.BackColor = Ui.Pale;
        btnCancel.ForeColor = Ui.Dark;
        btnCancel.Location = new Point(bottomPanel.Width - 280, 14);
        btnCancel.Height = 38;
        btnCancel.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        btnCancel.Click += (s, e) => { DialogResult = DialogResult.Cancel; Close(); };
        bottomPanel.Controls.Add(btnCancel);

        Controls.Add(bottomPanel);
        bottomPanel.BringToFront();
    }

    private void ChoosePoster()
    {
        using var ofd = new OpenFileDialog
        {
            Title = "Oyun Afişi Seçin",
            Filter = "Resim Dosyaları (*.png;*.jpg;*.jpeg;*.bmp;*.webp)|*.png;*.jpg;*.jpeg;*.bmp;*.webp|Tüm Dosyalar (*.*)|*.*"
        };

        if (ofd.ShowDialog() == DialogResult.OK)
        {
            try
            {
                // Uygulamanın posters klasörüne kopyalayalım
                string postersDir = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Resources", "posters");
                if (!Directory.Exists(postersDir)) Directory.CreateDirectory(postersDir);

                string ext = Path.GetExtension(ofd.FileName);
                string newFileName = "play_" + DateTime.Now.Ticks + ext;
                string destPath = Path.Combine(postersDir, newFileName);

                File.Copy(ofd.FileName, destPath, true);

                _selectedPosterPath = destPath;
                using var fs = new FileStream(destPath, FileMode.Open, FileAccess.Read);
                _picPosterPreview.Image = Image.FromStream(fs);
                _lblPosterInfo.Text = $"Seçildi: {Path.GetFileName(ofd.FileName)}";
                _lblPosterInfo.ForeColor = Ui.Green;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Görsel yüklenirken hata oluştu: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }

    private void SavePlay()
    {
        if (string.IsNullOrWhiteSpace(_txtTitle.Text))
        {
            MessageBox.Show("Lütfen oyun adını giriniz.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            _txtTitle.Focus();
            return;
        }

        if (string.IsNullOrWhiteSpace(_txtDescription.Text))
        {
            MessageBox.Show("Lütfen oyun açıklamasını giriniz.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            _txtDescription.Focus();
            return;
        }

        NewPlay = new Play
        {
            Title = _txtTitle.Text.Trim(),
            Genre = _cmbGenre.SelectedItem?.ToString() ?? "Dram",
            DurationMinutes = (int)_numDuration.Value,
            AgeLimit = _cmbAgeLimit.SelectedItem?.ToString() ?? "Genel",
            Description = _txtDescription.Text.Trim(),
            PosterImage = _selectedPosterPath
        };

        DialogResult = DialogResult.OK;
        Close();
    }
}
