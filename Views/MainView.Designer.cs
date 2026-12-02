
namespace SahneO.Views;

partial class MainView
{
    private System.ComponentModel.IContainer? components = null;

    private TableLayoutPanel mainLayout = null!;
    private Panel headerPanel = null!;
    private PictureBox picLogo = null!;
    private Label lblWelcome = null!;
    private Label lblSubtitle = null!;

    private FlowLayoutPanel navPanel = null!;
    private Button btnReset = null!;
    private Button btnReservations = null!;
    private Button btnProfile = null!;
    private Button btnLogout = null!;

    private Panel filterPanel = null!;
    private TableLayoutPanel filterLayout = null!;
    private ComboBox cmbCity = null!;
    private ComboBox cmbCategory = null!;
    private ComboBox cmbHall = null!;
    private ComboBox cmbDate = null!;
    private Button btnFilter = null!;

    private TableLayoutPanel contentLayout = null!;
    private Panel leftPanel = null!;
    private Panel rightPanel = null!;
    private Label lblPlaysTitle = null!;
    private Label lblDetailTitle = null!;
    private ListBox playsList = null!;
    private TextBox txtDescription = null!;
    private Label lblSession = null!;
    private ComboBox cmbSessions = null!;
    private Button btnChooseSeats = null!;

    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
            components.Dispose();

        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        mainLayout = new TableLayoutPanel();
        headerPanel = new Panel();
        picLogo = new PictureBox();
        lblWelcome = new Label();
        lblSubtitle = new Label();
        navPanel = new FlowLayoutPanel();
        btnReset = new Button();
        btnReservations = new Button();
        btnProfile = new Button();
        btnLogout = new Button();
        filterPanel = new Panel();
        filterLayout = new TableLayoutPanel();
        btnFilter = new Button();
        contentLayout = new TableLayoutPanel();
        leftPanel = new Panel();
        playsList = new ListBox();
        lblPlaysTitle = new Label();
        rightPanel = new Panel();
        detailLayout = new TableLayoutPanel();
        lblDetailTitle = new Label();
        txtDescription = new TextBox();
        lblSession = new Label();
        cmbSessions = new ComboBox();
        btnChooseSeats = new Button();
        cmbCity = new ComboBox();
        cmbCategory = new ComboBox();
        cmbHall = new ComboBox();
        cmbDate = new ComboBox();
        mainLayout.SuspendLayout();
        headerPanel.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)picLogo).BeginInit();
        navPanel.SuspendLayout();
        filterPanel.SuspendLayout();
        filterLayout.SuspendLayout();
        contentLayout.SuspendLayout();
        leftPanel.SuspendLayout();
        rightPanel.SuspendLayout();
        detailLayout.SuspendLayout();
        SuspendLayout();
        // 
        // mainLayout
        // 
        mainLayout.BackColor = Color.FromArgb(239, 245, 234);
        mainLayout.ColumnCount = 1;
        mainLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 20F));
        mainLayout.Controls.Add(headerPanel, 0, 0);
        mainLayout.Controls.Add(navPanel, 0, 1);
        mainLayout.Controls.Add(filterPanel, 0, 2);
        mainLayout.Controls.Add(contentLayout, 0, 3);
        mainLayout.Dock = DockStyle.Fill;
        mainLayout.Location = new Point(0, 0);
        mainLayout.Margin = new Padding(0);
        mainLayout.Name = "mainLayout";
        mainLayout.RowCount = 4;
        mainLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 105F));
        mainLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 58F));
        mainLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 115F));
        mainLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        mainLayout.Size = new Size(1100, 760);
        mainLayout.TabIndex = 0;
        // 
        // headerPanel
        // 
        headerPanel.BackColor = Color.White;
        headerPanel.Controls.Add(picLogo);
        headerPanel.Controls.Add(lblWelcome);
        headerPanel.Controls.Add(lblSubtitle);
        headerPanel.Dock = DockStyle.Fill;
        headerPanel.Location = new Point(3, 3);
        headerPanel.Name = "headerPanel";
        headerPanel.Padding = new Padding(18, 10, 18, 10);
        headerPanel.Size = new Size(1094, 99);
        headerPanel.TabIndex = 0;
        // 
        // picLogo
        // 
        picLogo.BackColor = Color.Transparent;
        picLogo.Location = new Point(18, 10);
        picLogo.Name = "picLogo";
        picLogo.Size = new Size(115, 80);
        picLogo.SizeMode = PictureBoxSizeMode.Zoom;
        picLogo.TabIndex = 0;
        picLogo.TabStop = false;
        // 
        // lblWelcome
        // 
        lblWelcome.AutoSize = true;
        lblWelcome.Font = new Font("Segoe UI", 15F, FontStyle.Bold);
        lblWelcome.ForeColor = Color.FromArgb(99, 130, 77);
        lblWelcome.Location = new Point(150, 25);
        lblWelcome.Name = "lblWelcome";
        lblWelcome.Size = new Size(128, 35);
        lblWelcome.TabIndex = 1;
        lblWelcome.Text = "Merhaba!";
        // 
        // lblSubtitle
        // 
        lblSubtitle.AutoSize = true;
        lblSubtitle.Font = new Font("Segoe UI", 9F);
        lblSubtitle.ForeColor = Color.FromArgb(105, 115, 101);
        lblSubtitle.Location = new Point(151, 58);
        lblSubtitle.Name = "lblSubtitle";
        lblSubtitle.Size = new Size(288, 20);
        lblSubtitle.TabIndex = 2;
        lblSubtitle.Text = "SahneO'da sahnenin en güzel yerini keşfet.";
        // 
        // navPanel
        // 
        navPanel.BackColor = Color.White;
        navPanel.Controls.Add(btnReset);
        navPanel.Controls.Add(btnReservations);
        navPanel.Controls.Add(btnProfile);
        navPanel.Controls.Add(btnLogout);
        navPanel.Dock = DockStyle.Fill;
        navPanel.Location = new Point(3, 108);
        navPanel.Name = "navPanel";
        navPanel.Padding = new Padding(16, 10, 16, 8);
        navPanel.Size = new Size(1094, 52);
        navPanel.TabIndex = 1;
        navPanel.WrapContents = false;
        // 
        // btnReset
        // 
        btnReset.BackColor = Color.FromArgb(239, 245, 234);
        btnReset.ForeColor = Color.FromArgb(44, 57, 43);
        btnReset.Location = new Point(19, 13);
        btnReset.Name = "btnReset";
        btnReset.Size = new Size(190, 38);
        btnReset.TabIndex = 0;
        btnReset.Text = "Tümünü Göster / Sıfırla";
        btnReset.UseVisualStyleBackColor = false;
        // 
        // btnReservations
        // 
        btnReservations.Location = new Point(215, 13);
        btnReservations.Name = "btnReservations";
        btnReservations.Size = new Size(165, 38);
        btnReservations.TabIndex = 1;
        btnReservations.Text = "Rezervasyonlarım";
        // 
        // btnProfile
        // 
        btnProfile.Location = new Point(386, 13);
        btnProfile.Name = "btnProfile";
        btnProfile.Size = new Size(130, 38);
        btnProfile.TabIndex = 2;
        btnProfile.Text = "👤  Profilim";
        // 
        // btnLogout
        // 
        btnLogout.Location = new Point(522, 13);
        btnLogout.Name = "btnLogout";
        btnLogout.Size = new Size(90, 38);
        btnLogout.TabIndex = 3;
        btnLogout.Text = "Çıkış";
        // 
        // filterPanel
        // 
        filterPanel.BackColor = Color.FromArgb(239, 245, 234);
        filterPanel.Controls.Add(filterLayout);
        filterPanel.Dock = DockStyle.Fill;
        filterPanel.Location = new Point(3, 166);
        filterPanel.Name = "filterPanel";
        filterPanel.Padding = new Padding(18, 12, 18, 12);
        filterPanel.Size = new Size(1094, 99);
        filterPanel.TabIndex = 2;
        // 
        // filterLayout
        // 
        filterLayout.BackColor = Color.White;
        filterLayout.CellBorderStyle = TableLayoutPanelCellBorderStyle.Single;
        filterLayout.ColumnCount = 5;
        filterLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 22F));
        filterLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 22F));
        filterLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 22F));
        filterLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 22F));
        filterLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 12F));
        filterLayout.Controls.Add(btnFilter, 4, 0);

        filterLayout.Dock = DockStyle.Fill;
        filterLayout.Location = new Point(18, 12);
        filterLayout.Name = "filterLayout";
        filterLayout.Padding = new Padding(4);
        filterLayout.RowCount = 1;
        filterLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        filterLayout.Size = new Size(1058, 75);
        filterLayout.TabIndex = 0;
        // 
        // btnFilter
        // 
        btnFilter.Dock = DockStyle.Fill;
        btnFilter.Location = new Point(926, 6);
        btnFilter.Margin = new Padding(4);
        btnFilter.Name = "btnFilter";
        btnFilter.Size = new Size(118, 63);
        btnFilter.TabIndex = 0;
        btnFilter.Text = "Filtrele";
        // 
        // contentLayout
        // 
        contentLayout.BackColor = Color.FromArgb(239, 245, 234);
        contentLayout.ColumnCount = 2;
        contentLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 63F));
        contentLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 37F));
        contentLayout.Controls.Add(leftPanel, 0, 0);
        contentLayout.Controls.Add(rightPanel, 1, 0);
        contentLayout.Dock = DockStyle.Fill;
        contentLayout.Location = new Point(3, 271);
        contentLayout.Name = "contentLayout";
        contentLayout.Padding = new Padding(16, 10, 16, 16);
        contentLayout.RowCount = 1;
        contentLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 20F));
        contentLayout.Size = new Size(1094, 486);
        contentLayout.TabIndex = 3;
        contentLayout.Paint += contentLayout_Paint;
        // 
        // leftPanel
        // 
        leftPanel.BackColor = Color.White;
        leftPanel.Controls.Add(playsList);
        leftPanel.Controls.Add(lblPlaysTitle);
        leftPanel.Dock = DockStyle.Fill;
        leftPanel.Location = new Point(16, 10);
        leftPanel.Margin = new Padding(0, 0, 8, 0);
        leftPanel.Name = "leftPanel";
        leftPanel.Padding = new Padding(12);
        leftPanel.Size = new Size(576, 460);
        leftPanel.TabIndex = 0;
        // 
        // playsList
        // 
        playsList.BackColor = Color.White;
        playsList.BorderStyle = BorderStyle.None;
        playsList.Dock = DockStyle.Fill;
        playsList.Font = new Font("Segoe UI", 11F);
        playsList.ForeColor = Color.FromArgb(44, 57, 43);
        playsList.ItemHeight = 25;
        playsList.Location = new Point(12, 57);
        playsList.Name = "playsList";
        playsList.Size = new Size(552, 391);
        playsList.TabIndex = 0;
        // 
        // lblPlaysTitle
        // 
        lblPlaysTitle.Dock = DockStyle.Top;
        lblPlaysTitle.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        lblPlaysTitle.ForeColor = Color.FromArgb(99, 130, 77);
        lblPlaysTitle.Location = new Point(12, 12);
        lblPlaysTitle.Name = "lblPlaysTitle";
        lblPlaysTitle.Size = new Size(552, 45);
        lblPlaysTitle.TabIndex = 1;
        lblPlaysTitle.Text = "🎭  Oyunlar";
        lblPlaysTitle.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // rightPanel
        // 
        rightPanel.BackColor = Color.White;
        rightPanel.Controls.Add(detailLayout);
        rightPanel.Dock = DockStyle.Fill;
        rightPanel.Location = new Point(608, 10);
        rightPanel.Margin = new Padding(8, 0, 0, 0);
        rightPanel.Name = "rightPanel";
        rightPanel.Padding = new Padding(16);
        rightPanel.Size = new Size(470, 460);
        rightPanel.TabIndex = 1;
        // 
        // detailLayout
        // 
        detailLayout.BackColor = Color.White;
        detailLayout.ColumnCount = 1;
        detailLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 20F));
        detailLayout.Controls.Add(lblDetailTitle, 0, 0);
        detailLayout.Controls.Add(txtDescription, 0, 1);
        detailLayout.Controls.Add(lblSession, 0, 2);
        detailLayout.Controls.Add(cmbSessions, 0, 3);
        detailLayout.Controls.Add(btnChooseSeats, 0, 4);
        detailLayout.Dock = DockStyle.Fill;
        detailLayout.Location = new Point(16, 16);
        detailLayout.Name = "detailLayout";
        detailLayout.RowCount = 5;
        detailLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 45F));
        detailLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        detailLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 32F));
        detailLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 45F));
        detailLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 52F));
        detailLayout.Size = new Size(438, 428);
        detailLayout.TabIndex = 0;
        // 
        // lblDetailTitle
        // 
        lblDetailTitle.Dock = DockStyle.Fill;
        lblDetailTitle.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        lblDetailTitle.ForeColor = Color.FromArgb(99, 130, 77);
        lblDetailTitle.Location = new Point(3, 0);
        lblDetailTitle.Name = "lblDetailTitle";
        lblDetailTitle.Size = new Size(432, 45);
        lblDetailTitle.TabIndex = 0;
        lblDetailTitle.Text = "📋  Oyun Detayı";
        lblDetailTitle.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // txtDescription
        // 
        txtDescription.BackColor = Color.White;
        txtDescription.BorderStyle = BorderStyle.None;
        txtDescription.Dock = DockStyle.Fill;
        txtDescription.Font = new Font("Segoe UI", 10F);
        txtDescription.ForeColor = Color.FromArgb(44, 57, 43);
        txtDescription.Location = new Point(3, 48);
        txtDescription.Multiline = true;
        txtDescription.Name = "txtDescription";
        txtDescription.ReadOnly = true;
        txtDescription.ScrollBars = ScrollBars.Vertical;
        txtDescription.Size = new Size(432, 248);
        txtDescription.TabIndex = 1;
        // 
        // lblSession
        // 
        lblSession.Dock = DockStyle.Fill;
        lblSession.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        lblSession.ForeColor = Color.FromArgb(105, 115, 101);
        lblSession.Location = new Point(3, 299);
        lblSession.Name = "lblSession";
        lblSession.Size = new Size(432, 32);
        lblSession.TabIndex = 2;
        lblSession.Text = "Seans seç";
        lblSession.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // cmbSessions
        // 
        cmbSessions.Dock = DockStyle.Fill;
        cmbSessions.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbSessions.Font = new Font("Segoe UI", 10F);
        cmbSessions.Location = new Point(0, 335);
        cmbSessions.Margin = new Padding(0, 4, 0, 4);
        cmbSessions.Name = "cmbSessions";
        cmbSessions.Size = new Size(438, 31);
        cmbSessions.TabIndex = 3;
        // 
        // btnChooseSeats
        // 
        btnChooseSeats.Dock = DockStyle.Fill;
        btnChooseSeats.Location = new Point(0, 381);
        btnChooseSeats.Margin = new Padding(0, 5, 0, 0);
        btnChooseSeats.Name = "btnChooseSeats";
        btnChooseSeats.Size = new Size(438, 47);
        btnChooseSeats.TabIndex = 4;
        btnChooseSeats.Text = "Koltuk Seç ve Rezerve Et";
        // 
        // cmbCity
        // 
        cmbCity.Location = new Point(0, 0);
        cmbCity.Name = "cmbCity";
        cmbCity.Size = new Size(121, 28);
        cmbCity.TabIndex = 0;
        // 
        // cmbCategory
        // 
        cmbCategory.Location = new Point(0, 0);
        cmbCategory.Name = "cmbCategory";
        cmbCategory.Size = new Size(121, 28);
        cmbCategory.TabIndex = 0;
        // 
        // cmbHall
        // 
        cmbHall.Location = new Point(0, 0);
        cmbHall.Name = "cmbHall";
        cmbHall.Size = new Size(121, 28);
        cmbHall.TabIndex = 0;
        // 
        // cmbDate
        // 
        cmbDate.Location = new Point(0, 0);
        cmbDate.Name = "cmbDate";
        cmbDate.Size = new Size(121, 28);
        cmbDate.TabIndex = 0;
        // 
        // MainView
        // 
        AutoScaleDimensions = new SizeF(9F, 23F);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = Color.FromArgb(239, 245, 234);
        ClientSize = new Size(1100, 760);
        Controls.Add(mainLayout);
        Font = new Font("Segoe UI", 10F);
        MinimumSize = new Size(850, 600);
        Name = "MainView";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "SahneO | Ana Sayfa";
        mainLayout.ResumeLayout(false);
        headerPanel.ResumeLayout(false);
        headerPanel.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)picLogo).EndInit();
        navPanel.ResumeLayout(false);
        filterPanel.ResumeLayout(false);
        filterLayout.ResumeLayout(false);
        contentLayout.ResumeLayout(false);
        leftPanel.ResumeLayout(false);
        rightPanel.ResumeLayout(false);
        detailLayout.ResumeLayout(false);
        detailLayout.PerformLayout();
        ResumeLayout(false);
    }

    private static Panel CreateFilterColumn(string title, ComboBox combo)
    {
        Panel panel = new Panel();
        panel.Dock = DockStyle.Fill;
        panel.Padding = new Padding(8, 6, 8, 6);
        panel.BackColor = Color.White;

        Label label = new Label();
        label.Text = title;
        label.Dock = DockStyle.Top;
        label.Height = 22;
        label.Font = new Font("Segoe UI", 9F, FontStyle.Regular);
        label.ForeColor = Color.FromArgb(105, 115, 101);

        combo.Dock = DockStyle.Bottom;
        combo.Height = 28;
        combo.Margin = new Padding(0);

        panel.Controls.Add(label);
        panel.Controls.Add(combo);

        return panel;
    }

    private static void ConfigureFilter(ComboBox combo, string[] items)
    {
        combo.DropDownStyle = ComboBoxStyle.DropDownList;
        combo.Font = new Font("Segoe UI", 9F);
        combo.Items.AddRange(items);
        combo.SelectedIndex = 0;
        combo.Margin = new Padding(2);
    }

    private static void StyleButton(Button button, bool green)
    {
        button.FlatStyle = FlatStyle.Flat;
        button.FlatAppearance.BorderSize = 0;
        button.BackColor = green
            ? Color.FromArgb(112, 151, 91)
            : Color.FromArgb(239, 245, 234);
        button.ForeColor = green
            ? Color.White
            : Color.FromArgb(44, 57, 43);
        button.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        button.Cursor = Cursors.Hand;
    }

    private TableLayoutPanel detailLayout;
}
