using SahneO.Models;
using SahneO.Services;

namespace SahneO.Views;

public class AdminView : Form
{
    private readonly User _currentAdmin;
    private readonly AdminService _adminService = new();            
    private readonly TheatreService _theatreService = new();
    private DataGridView _gridHalls = null!;
    private DataGridView _gridUsers = null!;
    private DataGridView _gridPlays = null!;
    private TabControl _tabControl = null!;
    private Label[] _statValues = null!;
    private DataGridView _gridSessions = null!;
    private DataGridView _gridReservations = null!;

    public AdminView(User currentAdmin)
    {
        _currentAdmin = currentAdmin;
        Ui.Style(this);
        Text = "SahneO | Yönetici Paneli";
        MinimumSize = new Size(1050, 700);
        ClientSize = new Size(1150, 750);

        
        var header = Ui.Header("Yönetici Paneli", "Sistemdeki kullanıcıları ve sahnelenen tiyatro oyunlarını yönetin.");
        Controls.Add(header);

        
        var topBar = new Panel { Dock = DockStyle.Top, Height = 50, BackColor = Color.FromArgb(240, 248, 234), Padding = new Padding(20, 8, 20, 8) };
        var infoLabel = new Label
        {
            Text = $"👤  Giriş yapan yönetici: {_currentAdmin.FullName} ({_currentAdmin.Email})",
            Font = new Font("Segoe UI", 9.5f, FontStyle.Bold),
            ForeColor = Ui.Dark,
            Dock = DockStyle.Left,
            TextAlign = ContentAlignment.MiddleLeft,
            AutoSize = true
        };
        topBar.Controls.Add(infoLabel);
            
        var btnLogout = new Button
        {
            Text = "🚪 Çıkış Yap",
            Dock = DockStyle.Right,
            Width = 110,
            Height = 34,
            BackColor = Ui.Pale,
            ForeColor = Ui.Dark,
            FlatStyle = FlatStyle.Flat,
            Font = new Font("Segoe UI", 9.5f, FontStyle.Bold),
            Cursor = Cursors.Hand,
            TextAlign = ContentAlignment.MiddleCenter,
            Padding = new Padding(0)
        };
        btnLogout.FlatAppearance.BorderColor = Color.FromArgb(180, 195, 175);
        btnLogout.Click += (s, e) => Close();
        topBar.Controls.Add(btnLogout);

        Controls.Add(topBar);

       
        _tabControl = new TabControl
        {
            Dock = DockStyle.Fill,
            Font = new Font("Segoe UI", 10.5f, FontStyle.Bold),
            Padding = new Point(20, 8)
        };

        var tabHome = new TabPage("🏠  Ana Sayfa")
        {
            BackColor = Ui.Pale,
            Padding = new Padding(20)
        };

        var tabPlays = new TabPage("🎭  Oyun Yönetimi")
        {
            BackColor = Ui.Pale,
            Padding = new Padding(12)
        };

        var tabUsers = new TabPage("👥  Kullanıcı Yönetimi")
        {
            BackColor = Ui.Pale,
            Padding = new Padding(12)
        };
        var tabSessions = new TabPage("🎟️  Seans Yönetimi")
        {
            BackColor = Ui.Pale,
            Padding = new Padding(12)
        };

        var tabHalls = new TabPage("🏛️  Salon Yönetimi")
        {
            BackColor = Ui.Pale,
            Padding = new Padding(12)
        };

        var tabReservations = new TabPage("🎫  Bilet ve Rezervasyon")
        {
            BackColor = Ui.Pale,
            Padding = new Padding(12)
        };

        BuildHomeTab(tabHome);
        BuildPlaysTab(tabPlays);
        BuildSessionsTab(tabSessions);
        BuildHallsTab(tabHalls);    
        BuildUsersTab(tabUsers);
        BuildReservationsTab(tabReservations);


        _tabControl.TabPages.Add(tabHome);
        _tabControl.TabPages.Add(tabPlays);
        _tabControl.TabPages.Add(tabSessions);
        _tabControl.TabPages.Add(tabHalls);
        _tabControl.TabPages.Add(tabReservations);
        _tabControl.TabPages.Add(tabUsers);

        Controls.Add(_tabControl);
        _tabControl.BringToFront();     

        LoadPlays();
        LoadUsers();
        LoadDashboard();
        LoadSessions();
        LoadHalls();
        LoadReservations();
    }

    private void BuildPlaysTab(TabPage tab)
    {
        var toolbar = new Panel { Dock = DockStyle.Top, Height = 58, BackColor = Color.White, Padding = new Padding(15, 10, 15, 10) };
        toolbar.Controls.Add(new Label { Height = 1, Dock = DockStyle.Bottom, BackColor = Color.FromArgb(220, 230, 215) });

        var btnAddPlay = new Button
        {
            Text = "➕  Yeni Oyun Ekle",
            Location = new Point(15, 10),
            Size = new Size(160, 36),
            BackColor = Ui.Green,
            ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat,
            Font = new Font("Segoe UI", 9.5f, FontStyle.Bold),
            Cursor = Cursors.Hand,
            TextAlign = ContentAlignment.MiddleCenter
        };
        btnAddPlay.FlatAppearance.BorderSize = 0;
        btnAddPlay.Click += (s, e) => OpenAddPlayDialog();
        toolbar.Controls.Add(btnAddPlay);

        var btnEditPlay = new Button
        {
            Text = "✏️  Oyunu Düzenle",
            Location = new Point(185, 10),
            Size = new Size(175, 36),
            BackColor = Color.FromArgb(90, 130, 170),
            ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat,
            Font = new Font("Segoe UI", 9.5f, FontStyle.Bold),
            Cursor = Cursors.Hand,
            TextAlign = ContentAlignment.MiddleCenter
        };
        btnEditPlay.FlatAppearance.BorderSize = 0;
        btnEditPlay.Click += (s, e) => EditSelectedPlay();
        toolbar.Controls.Add(btnEditPlay);

        var btnDeletePlay = new Button
        {
            Text = "✕  Seçili Oyunu Sil",
            Location = new Point(370, 10),
            Size = new Size(165, 36),
            BackColor = Color.FromArgb(215, 85, 85),
            ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat,
            Font = new Font("Segoe UI", 9.5f, FontStyle.Bold),
            Cursor = Cursors.Hand,
            TextAlign = ContentAlignment.MiddleCenter
        };
        btnDeletePlay.FlatAppearance.BorderSize = 0;
        btnDeletePlay.Click += (s, e) => DeleteSelectedPlay();
        toolbar.Controls.Add(btnDeletePlay);

        var btnRefreshPlays = new Button
        {
            Text = "⟳  Yenile",
            Location = new Point(545, 10),
            Size = new Size(100, 36),
            BackColor = Ui.Pale,
            ForeColor = Ui.Dark,
            FlatStyle = FlatStyle.Flat,
            Font = new Font("Segoe UI", 9.5f, FontStyle.Bold),
            Cursor = Cursors.Hand,
            TextAlign = ContentAlignment.MiddleCenter
        };
        btnRefreshPlays.FlatAppearance.BorderColor = Color.FromArgb(190, 205, 185);
        btnRefreshPlays.Click += (s, e) => LoadPlays();
        toolbar.Controls.Add(btnRefreshPlays);

        var searchPanel = new Panel
        {
            Size = new Size(240, 36),
            Location = new Point(660, 10),
            BackColor = Color.White,    
            BorderStyle = BorderStyle.FixedSingle
        };

        var searchIcon = new Label
        {
            Text = "🔍",
            Size = new Size(26, 26),
            Location = new Point(4, 4),
            TextAlign = ContentAlignment.MiddleCenter,
            BackColor = Color.White,
            Font = new Font("Segoe UI Emoji", 9.5f)
        };

        var txtSearchPlay = new TextBox
        {
            Size = new Size(165, 24),
            Location = new Point(32, 6),
            BorderStyle = BorderStyle.None,
            Font = new Font("Segoe UI", 9.5f),
            BackColor = Color.White,
            PlaceholderText = "Oyun ara..."
        };

        var btnSearch = new Button
        {
            Text = "⌕",
            Size = new Size(32, 28),
            Location = new Point(202, 3),
            BackColor = Color.FromArgb(115, 150, 95),
            ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat,
            Cursor = Cursors.Hand,
            Font = new Font("Segoe UI", 11, FontStyle.Bold),
            TextAlign = ContentAlignment.MiddleCenter,
            Padding = new Padding(0)
        };
        btnSearch.FlatAppearance.BorderSize = 0;
        void SearchPlays()
        {
            string search = txtSearchPlay.Text.Trim();

            foreach (DataGridViewRow row in _gridPlays.Rows)
            {
                string title = row.Cells["colPlayTitle"].Value?.ToString() ?? "";
                string genre = row.Cells["colPlayGenre"].Value?.ToString() ?? "";

                row.Visible =
                    title.Contains(search, StringComparison.CurrentCultureIgnoreCase) ||
                    genre.Contains(search, StringComparison.CurrentCultureIgnoreCase);
            }
        }
        btnSearch.Click += (s, e) => SearchPlays();
        txtSearchPlay.TextChanged += (s, e) => SearchPlays();

        searchPanel.Controls.Add(searchIcon);
        searchPanel.Controls.Add(txtSearchPlay);
        searchPanel.Controls.Add(btnSearch);

        toolbar.Controls.Add(searchPanel);
        searchPanel.BringToFront();

        _gridPlays = CreateStyledGrid();
        _gridPlays.Columns.Add(new DataGridViewTextBoxColumn { Name = "colPlayId", HeaderText = "ID", FillWeight = 30, DefaultCellStyle = { Alignment = DataGridViewContentAlignment.MiddleCenter } });
        _gridPlays.Columns.Add(new DataGridViewTextBoxColumn { Name = "colPlayTitle", HeaderText = "Oyun Başlığı", FillWeight = 160 });
        _gridPlays.Columns.Add(new DataGridViewTextBoxColumn { Name = "colPlayGenre", HeaderText = "Tür / Kategori", FillWeight = 100, DefaultCellStyle = { Alignment = DataGridViewContentAlignment.MiddleCenter } });
        _gridPlays.Columns.Add(new DataGridViewTextBoxColumn { Name = "colPlayDuration", HeaderText = "Süre (Dk)", FillWeight = 60, DefaultCellStyle = { Alignment = DataGridViewContentAlignment.MiddleCenter } });
        _gridPlays.Columns.Add(new DataGridViewTextBoxColumn { Name = "colPlayAge", HeaderText = "Yaş Sınırı", FillWeight = 60, DefaultCellStyle = { Alignment = DataGridViewContentAlignment.MiddleCenter } });
        _gridPlays.Columns.Add(new DataGridViewTextBoxColumn { Name = "colPlayPoster", HeaderText = "Afiş Durumu", FillWeight = 90, DefaultCellStyle = { Alignment = DataGridViewContentAlignment.MiddleCenter } });

        tab.Controls.Add(_gridPlays);
        tab.Controls.Add(toolbar);
    }

    private void BuildSessionsTab(TabPage tab)
    {
        var toolbar = new Panel
        {
            Dock = DockStyle.Top,
            Height = 58,
            BackColor = Color.White,
            Padding = new Padding(15, 10, 15, 10)
        };
        toolbar.Controls.Add(new Label { Height = 1, Dock = DockStyle.Bottom, BackColor = Color.FromArgb(220, 230, 215) });

        var btnAddSession = new Button
        {
            Text = "➕  Yeni Seans Ekle",
            Location = new Point(15, 10),
            Size = new Size(160, 36),
            BackColor = Ui.Green,
            ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat,
            Font = new Font("Segoe UI", 9.5f, FontStyle.Bold),
            Cursor = Cursors.Hand,
            TextAlign = ContentAlignment.MiddleCenter
        };
        btnAddSession.FlatAppearance.BorderSize = 0;
        btnAddSession.Click += (s, e) => OpenAddSessionDialog();
        toolbar.Controls.Add(btnAddSession);

        var btnEditSession = new Button
        {
            Text = "✏️  Seansı Düzenle",
            Location = new Point(185, 10),
            Size = new Size(175, 36),
            BackColor = Color.FromArgb(90, 130, 170),
            ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat,
            Font = new Font("Segoe UI", 9.5f, FontStyle.Bold),
            Cursor = Cursors.Hand,
            TextAlign = ContentAlignment.MiddleCenter
        };
        btnEditSession.FlatAppearance.BorderSize = 0;
        btnEditSession.Click += (s, e) => EditSelectedSession();
        toolbar.Controls.Add(btnEditSession);

        var btnDeleteSession = new Button
        {
            Text = "✕  Seansı Sil",
            Location = new Point(370, 10),
            Size = new Size(140, 36),
            BackColor = Color.FromArgb(215, 85, 85),
            ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat,
            Font = new Font("Segoe UI", 9.5f, FontStyle.Bold),
            Cursor = Cursors.Hand,
            TextAlign = ContentAlignment.MiddleCenter
        };
        btnDeleteSession.FlatAppearance.BorderSize = 0;
        btnDeleteSession.Click += (s, e) => DeleteSelectedSession();
        toolbar.Controls.Add(btnDeleteSession);

        var btnRefreshSessions = new Button
        {
            Text = "⟳  Yenile",
            Location = new Point(520, 10),
            Size = new Size(100, 36),
            BackColor = Ui.Pale,
            ForeColor = Ui.Dark,
            FlatStyle = FlatStyle.Flat,
            Font = new Font("Segoe UI", 9.5f, FontStyle.Bold),
            Cursor = Cursors.Hand,
            TextAlign = ContentAlignment.MiddleCenter
        };
        btnRefreshSessions.FlatAppearance.BorderColor = Color.FromArgb(190, 205, 185);
        btnRefreshSessions.Click += (s, e) => LoadSessions();
        toolbar.Controls.Add(btnRefreshSessions);

        var searchPanel = new Panel
        {
            Size = new Size(260, 36),
            Location = new Point(635, 10),
            BackColor = Color.White,
            BorderStyle = BorderStyle.FixedSingle
        };

        var searchIcon = new Label
        {
            Text = "🔍",
            Size = new Size(26, 26),
            Location = new Point(4, 4),
            TextAlign = ContentAlignment.MiddleCenter,
            Font = new Font("Segoe UI Emoji", 9.5f)
        };

        var txtSearchSession = new TextBox
        {
            Size = new Size(185, 24),
            Location = new Point(32, 6),
            BorderStyle = BorderStyle.None,
            Font = new Font("Segoe UI", 9.5f),
            PlaceholderText = "Oyun veya salon ara..."
        };

        var btnSearch = new Button
        {
            Text = "⌕",
            Size = new Size(32, 28),
            Location = new Point(222, 3),   
            BackColor = Color.FromArgb(115, 150, 95),
            ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat,
            Cursor = Cursors.Hand,
            Font = new Font("Segoe UI", 11, FontStyle.Bold),
            TextAlign = ContentAlignment.MiddleCenter,
            Padding = new Padding(0)
        };

        btnSearch.FlatAppearance.BorderSize = 0;

       

        void SearchSessions()
        {
            string search = txtSearchSession.Text.Trim();

            foreach (DataGridViewRow row in _gridSessions.Rows)
            {
                string play = row.Cells["colSessionPlay"].Value?.ToString() ?? "";
                string hall = row.Cells["colSessionHall"].Value?.ToString() ?? "";

                row.Visible =
                    play.Contains(search, StringComparison.CurrentCultureIgnoreCase) ||
                    hall.Contains(search, StringComparison.CurrentCultureIgnoreCase);
            }
        }

        btnSearch.Click += (s, e) => SearchSessions();
            txtSearchSession.TextChanged += (s, e) => SearchSessions();

            searchPanel.Controls.Add(searchIcon);
            searchPanel.Controls.Add(txtSearchSession);
            searchPanel.Controls.Add(btnSearch);

            toolbar.Controls.Add(searchPanel);


            tab.Controls.Add(toolbar);

        _gridSessions = CreateStyledGrid();

        _gridSessions.Columns.Add(new DataGridViewTextBoxColumn
        {
            Name = "colSessionId",
            HeaderText = "ID",
            FillWeight = 35
        });

        _gridSessions.Columns.Add(new DataGridViewTextBoxColumn
        {
            Name = "colSessionPlay",
            HeaderText = "Oyun",
            FillWeight = 150
        });

        _gridSessions.Columns.Add(new DataGridViewTextBoxColumn
        {
            Name = "colSessionHall",
            HeaderText = "Salon",
            FillWeight = 90
        });

        _gridSessions.Columns.Add(new DataGridViewTextBoxColumn
        {
            Name = "colSessionDate",
            HeaderText = "Tarih ve Saat",
            FillWeight = 100
        });

        _gridSessions.Columns.Add(new DataGridViewTextBoxColumn
        {
            Name = "colSessionPrice",
            HeaderText = "Bilet Fiyatı",
            FillWeight = 80
        });

        tab.Controls.Add(_gridSessions);
        tab.Controls.Add(toolbar);
    }

    private void BuildHallsTab(TabPage tab)
    {
        var toolbar = new Panel
        {
            Dock = DockStyle.Top,
            Height = 58,
            BackColor = Color.White,
            Padding = new Padding(15, 10, 15, 10)
        };
        toolbar.Controls.Add(new Label { Height = 1, Dock = DockStyle.Bottom, BackColor = Color.FromArgb(220, 230, 215) });

        var searchPanelHall = new Panel
        {
            Size = new Size(260, 36),
            Location = new Point(625, 10),
            BackColor = Color.White,
            BorderStyle = BorderStyle.FixedSingle
        };

        var searchIconHall = new Label
        {
            Text = "🔍",
            Size = new Size(26, 26),
            Location = new Point(4, 4),
            TextAlign = ContentAlignment.MiddleCenter,
            Font = new Font("Segoe UI Emoji", 9.5f)
        };

        var txtSearchHall = new TextBox
        {
            Size = new Size(185, 24),
            Location = new Point(32, 6),
            BorderStyle = BorderStyle.None,
            Font = new Font("Segoe UI", 9.5f),
            PlaceholderText = "Salon ara..."
        };

        var btnSearchHall = new Button
        {
            Text = "⌕",
            Size = new Size(32, 28),
            Location = new Point(222, 3),
            BackColor = Ui.Green,
            ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat,
            Cursor = Cursors.Hand,
            Font = new Font("Segoe UI", 11, FontStyle.Bold),
            TextAlign = ContentAlignment.MiddleCenter,
            Padding = new Padding(0)
        };
        btnSearchHall.FlatAppearance.BorderSize = 0;

        searchPanelHall.Controls.Add(searchIconHall);
        searchPanelHall.Controls.Add(txtSearchHall);
        searchPanelHall.Controls.Add(btnSearchHall);

        var btnAddHall = new Button
        {
            Text = "➕  Salon Ekle",
            Location = new Point(15, 10),
            Size = new Size(150, 36),
            BackColor = Ui.Green,
            ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat,
            Font = new Font("Segoe UI", 9.5f, FontStyle.Bold),
            Cursor = Cursors.Hand,
            TextAlign = ContentAlignment.MiddleCenter
        };
        btnAddHall.FlatAppearance.BorderSize = 0;

        btnAddHall.Click += (s, e) =>
        {
            using var form = new Form
            {
                Text = "Yeni Salon Ekle",
                Size = new Size(380, 300),
                StartPosition = FormStartPosition.CenterParent,
                FormBorderStyle = FormBorderStyle.FixedDialog,
                MaximizeBox = false,
                MinimizeBox = false,
                BackColor = Ui.Pale
            };

            var lblName = new Label { Text = "Salon Adı", Location = new Point(25, 25), AutoSize = true };
            var txtName = new TextBox { Location = new Point(25, 50), Width = 310 };

            var lblRows = new Label { Text = "Sıra Sayısı", Location = new Point(25, 90), AutoSize = true };
            var numRows = new NumericUpDown { Location = new Point(25, 115), Width = 140, Minimum = 1, Maximum = 100, Value = 10 };

            var lblSeats = new Label { Text = "Sıra Başına Koltuk", Location = new Point(195, 90), AutoSize = true };
            var numSeats = new NumericUpDown { Location = new Point(195, 115), Width = 140, Minimum = 1, Maximum = 100, Value = 10 };

            var btnSave = Ui.Button("Kaydet");
            btnSave.Location = new Point(25, 180);
            btnSave.Width = 310;
            btnSave.Height = 40;
            btnSave.BackColor = Ui.Green;
            btnSave.ForeColor = Color.White;

            btnSave.Click += (sender, args) =>
            {
                try
                {
                    _theatreService.AddHall(
                        txtName.Text,
                        (int)numRows.Value,
                        (int)numSeats.Value
                    );

                    MessageBox.Show("Salon başarıyla eklendi.");
                    form.DialogResult = DialogResult.OK;
                    form.Close();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message, "Hata");
                }
            };

            form.Controls.AddRange(new Control[]
            {
        lblName, txtName, lblRows, numRows,
        lblSeats, numSeats, btnSave
            });

            if (form.ShowDialog(this) == DialogResult.OK)
                LoadHalls();
        };

        var btnEditHall = new Button
        {
            Text = "✏️  Salonu Düzenle",
            Location = new Point(175, 10),
            Size = new Size(175, 36),
            BackColor = Color.FromArgb(90, 130, 170),
            ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat,
            Font = new Font("Segoe UI", 9.5f, FontStyle.Bold),
            Cursor = Cursors.Hand,
            TextAlign = ContentAlignment.MiddleCenter
        };
        btnEditHall.FlatAppearance.BorderSize = 0;
        btnEditHall.Click += (s, e) =>
        {
            if (_gridHalls.SelectedRows.Count == 0)
            {
                MessageBox.Show("Lütfen düzenlemek istediğiniz salonu seçin.");
                return;
            }

            int hallId = Convert.ToInt32(
                _gridHalls.SelectedRows[0].Cells["colHallId"].Value);

            string hallName = Convert.ToString(
                _gridHalls.SelectedRows[0].Cells["colHallName"].Value) ?? "";

            int hallRows = Convert.ToInt32(
                _gridHalls.SelectedRows[0].Cells["colHallRows"].Value);

            int hallSeats = Convert.ToInt32(
                _gridHalls.SelectedRows[0].Cells["colHallSeats"].Value);

            using var form = new Form
            {
                Text = "Salon Düzenle",
                Size = new Size(380, 300),
                StartPosition = FormStartPosition.CenterParent,
                FormBorderStyle = FormBorderStyle.FixedDialog,
                MaximizeBox = false,
                MinimizeBox = false,
                BackColor = Ui.Pale
            };

            var lblName = new Label { Text = "Salon Adı", Location = new Point(25, 25), AutoSize = true };
            var txtName = new TextBox { Location = new Point(25, 50), Width = 310, Text = hallName };

            var lblRows = new Label { Text = "Sıra Sayısı", Location = new Point(25, 90), AutoSize = true };
            var numRows = new NumericUpDown
            {
                Location = new Point(25, 115),
                Width = 140,
                Minimum = 1,
                Maximum = 100,
                Value = Math.Clamp(hallRows, 1, 100)
            };

            var lblSeats = new Label { Text = "Sıra Başına Koltuk", Location = new Point(195, 90), AutoSize = true };
            var numSeats = new NumericUpDown
            {
                Location = new Point(195, 115),
                Width = 140,
                Minimum = 1,
                Maximum = 100,
                Value = Math.Clamp(hallSeats, 1, 100)
            };

            var btnSave = Ui.Button("Değişiklikleri Kaydet");
            btnSave.Location = new Point(25, 180);
            btnSave.Width = 310;
            btnSave.Height = 40;
            btnSave.BackColor = Ui.Green;
            btnSave.ForeColor = Color.White;

            btnSave.Click += (sender, args) =>
            {
                try
                {
                    _theatreService.UpdateHall(
                        hallId,
                        txtName.Text,
                        (int)numRows.Value,
                        (int)numSeats.Value
                    );

                    MessageBox.Show("Salon başarıyla güncellendi.");
                    form.DialogResult = DialogResult.OK;
                    form.Close();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message, "Hata");
                }
            };

            form.Controls.AddRange(new Control[]
            {
        lblName, txtName, lblRows, numRows,
        lblSeats, numSeats, btnSave
            });

            if (form.ShowDialog(this) == DialogResult.OK)
                LoadHalls();
        };

        var btnDeleteHall = new Button
        {
            Text = "✕  Salonu Sil",
            Location = new Point(360, 10),
            Size = new Size(140, 36),
            BackColor = Color.FromArgb(215, 85, 85),
            ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat,
            Font = new Font("Segoe UI", 9.5f, FontStyle.Bold),
            Cursor = Cursors.Hand,
            TextAlign = ContentAlignment.MiddleCenter
        };
        btnDeleteHall.FlatAppearance.BorderSize = 0;
        btnDeleteHall.Click += (s, e) =>
        {
            if (_gridHalls.SelectedRows.Count == 0)
            {
                MessageBox.Show("Lütfen silmek istediğiniz salonu seçin.");
                return;
            }

            int hallId = Convert.ToInt32(
                _gridHalls.SelectedRows[0].Cells["colHallId"].Value);

            string hallName = Convert.ToString(
                _gridHalls.SelectedRows[0].Cells["colHallName"].Value) ?? "";

            var result = MessageBox.Show(
                $"'{hallName}' salonunu silmek istediğinize emin misiniz?",
                "Salon Silme",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (result != DialogResult.Yes)
                return;

            try
            {
                _theatreService.DeleteHall(hallId);
                MessageBox.Show("Salon başarıyla silindi.");
                LoadHalls();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Silme İşlemi Başarısız");
            }
        };

        var btnRefreshHalls = new Button
        {
            Text = "⟳  Yenile",
            Location = new Point(510, 10),
            Size = new Size(100, 36),
            BackColor = Ui.Pale,
            ForeColor = Ui.Dark,
            FlatStyle = FlatStyle.Flat,
            Font = new Font("Segoe UI", 9.5f, FontStyle.Bold),
            Cursor = Cursors.Hand,
            TextAlign = ContentAlignment.MiddleCenter
        };
        btnRefreshHalls.FlatAppearance.BorderColor = Color.FromArgb(190, 205, 185);

        toolbar.Controls.Add(btnAddHall);
        toolbar.Controls.Add(btnEditHall);
        toolbar.Controls.Add(btnDeleteHall);
        toolbar.Controls.Add(btnRefreshHalls);
        toolbar.Controls.Add(searchPanelHall);
        btnRefreshHalls.Click += (s, e) => LoadHalls();
        btnSearchHall.Click += (s, e) =>
        {
            string searchText = txtSearchHall.Text.Trim();

            _gridHalls.Rows.Clear();

            var halls = _theatreService.GetHalls();

            foreach (var hall in halls)
            {
                if (hall.Name.Contains(searchText, StringComparison.OrdinalIgnoreCase))
                {
                    _gridHalls.Rows.Add(
                        hall.Id,
                        hall.Name,
                        hall.Rows,
                        hall.SeatsPerRow
                    );
                }
            }
        };

        txtSearchHall.KeyDown += (s, e) =>
        {
            if (e.KeyCode == Keys.Enter)
            {
                btnSearchHall.PerformClick();
                e.SuppressKeyPress = true;
            }
        };

        _gridHalls = CreateStyledGrid(); ;

        _gridHalls.Columns.Add(new DataGridViewTextBoxColumn
        {
            Name = "colHallId",
            HeaderText = "ID",
            FillWeight = 35,
            DefaultCellStyle =
        {
            Alignment = DataGridViewContentAlignment.MiddleCenter
        }
        });

        _gridHalls.Columns.Add(new DataGridViewTextBoxColumn
        {
            Name = "colHallName",
            HeaderText = "Salon Adı",
            FillWeight = 150
        });

        _gridHalls.Columns.Add(new DataGridViewTextBoxColumn
        {
            Name = "colHallRows",
            HeaderText = "Sıra Sayısı",
            FillWeight = 90,
            DefaultCellStyle =
        {
            Alignment = DataGridViewContentAlignment.MiddleCenter
        }
        });

        _gridHalls.Columns.Add(new DataGridViewTextBoxColumn
        {
            Name = "colHallSeats",
            HeaderText = "Sıra Başına Koltuk",
            FillWeight = 110,
            DefaultCellStyle =
        {
            Alignment = DataGridViewContentAlignment.MiddleCenter
        }
        });

        tab.Controls.Add(_gridHalls);
        tab.Controls.Add(toolbar);
    }


    private void LoadSessions()
    {
        try
        {
            _gridSessions.Rows.Clear();

            var sessions = _adminService.GetAllSessions();

            foreach (var session in sessions)
            {
                _gridSessions.Rows.Add(
                    session.Id,
                    session.PlayTitle,
                    session.HallName,
                    session.StartsAt.ToString("dd.MM.yyyy HH:mm"),
                    session.TicketPrice.ToString("C0")
                );
            }
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                "Seanslar yüklenirken hata oluştu:\n" + ex.Message,
                "Hata",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error
            );
        }
    }
    private void LoadHalls()
    {
        _gridHalls.Rows.Clear();

        var halls = _theatreService.GetHalls();

        foreach (var hall in halls)
        {
            _gridHalls.Rows.Add(
                hall.Id,
                hall.Name,
                hall.Rows,
                hall.SeatsPerRow
            );
        }
    }

private void LoadReservations()
{
    _gridReservations.Rows.Clear();

    var reservations = _theatreService.GetAllReservations();

    foreach (var reservation in reservations)
    {
        _gridReservations.Rows.Add(
            reservation.Id,
            reservation.PlayTitle,
            reservation.HallName,
            reservation.StartsAt.ToString("dd.MM.yyyy HH:mm"),
            reservation.SeatCode,
            reservation.Price.ToString("C2"),
            reservation.Status
        );
    }
}

private void CancelSelectedReservation()
{
    if (_gridReservations.SelectedRows.Count == 0)
    {
        MessageBox.Show("Lütfen iptal edilecek rezervasyonu seçin.");
        return;
    }

    var row = _gridReservations.SelectedRows[0];

    int reservationId = Convert.ToInt32(
        row.Cells["colReservationId"].Value);

    string status = row.Cells["colReservationStatus"].Value?.ToString() ?? "";

    if (status != "Aktif")
    {
        MessageBox.Show("Yalnızca aktif rezervasyonlar iptal edilebilir.");
        return;
    }

    var result = MessageBox.Show(
        "Seçilen rezervasyonu iptal etmek istediğinize emin misiniz?",
        "Rezervasyon İptali",
        MessageBoxButtons.YesNo,
        MessageBoxIcon.Warning);

    if (result != DialogResult.Yes)
        return;

    try
    {
        _theatreService.CancelReservationByAdmin(reservationId);

        MessageBox.Show("Rezervasyon başarıyla iptal edildi.");
        LoadReservations();
    }
    catch (Exception ex)
    {
        MessageBox.Show(
            "Rezervasyon iptal edilemedi:\n" + ex.Message,
            "Hata",
            MessageBoxButtons.OK,
            MessageBoxIcon.Error);
    }
}

    private void BuildReservationsTab(TabPage tab)
    {
        var toolbar = new Panel
        {
            Dock = DockStyle.Top,
            Height = 58,
            BackColor = Color.White,
            Padding = new Padding(15, 8, 15, 8)
        };
        toolbar.Controls.Add(new Label
        {
            Height = 1,
            Dock = DockStyle.Bottom,
            BackColor = Color.FromArgb(220, 230, 215)
        });

        var btnCancel = Ui.Button("✕  Rezervasyonu İptal Et");
        btnCancel.AutoSize = false;
        btnCancel.MinimumSize = Size.Empty;
        btnCancel.MaximumSize = Size.Empty;
        btnCancel.Padding = new Padding(0);
        btnCancel.BackColor = Color.FromArgb(215, 85, 85);
        btnCancel.ForeColor = Color.White;
        btnCancel.Location = new Point(15, 8);
        btnCancel.Size = new Size(240, 42);
        btnCancel.Click += (s, e) => CancelSelectedReservation();
        toolbar.Controls.Add(btnCancel);

        var btnRefresh = Ui.Button("⟳  Yenile");
        btnRefresh.AutoSize = false;
        btnRefresh.MinimumSize = Size.Empty;
        btnRefresh.MaximumSize = Size.Empty;
        btnRefresh.Padding = new Padding(0);
        btnRefresh.BackColor = Ui.Pale;
        btnRefresh.ForeColor = Ui.Dark;
        btnRefresh.Location = new Point(270, 8);
        btnRefresh.Size = new Size(125, 42);
        btnRefresh.Click += (s, e) => LoadReservations();
        toolbar.Controls.Add(btnRefresh);

        _gridReservations = CreateStyledGrid();
        _gridReservations.Dock = DockStyle.Fill;
        _gridReservations.ColumnHeadersVisible = true;
        _gridReservations.ColumnHeadersHeight = 36;

        _gridReservations.Columns.Add(new DataGridViewTextBoxColumn
        {
            Name = "colReservationId",
            HeaderText = "Rezervasyon ID",
            FillWeight = 65
        });

        _gridReservations.Columns.Add(new DataGridViewTextBoxColumn
        {
            Name = "colReservationPlay",
            HeaderText = "Oyun",
            FillWeight = 130
        });

        _gridReservations.Columns.Add(new DataGridViewTextBoxColumn
        {
            Name = "colReservationHall",
            HeaderText = "Salon",
            FillWeight = 90
        });

        _gridReservations.Columns.Add(new DataGridViewTextBoxColumn
        {
            Name = "colReservationDate",
            HeaderText = "Seans Tarihi",
            FillWeight = 100
        });

        _gridReservations.Columns.Add(new DataGridViewTextBoxColumn
        {
            Name = "colReservationSeat",
            HeaderText = "Koltuk",
            FillWeight = 65
        });

        _gridReservations.Columns.Add(new DataGridViewTextBoxColumn
        {
            Name = "colReservationPrice",
            HeaderText = "Fiyat",
            FillWeight = 65
        });

        _gridReservations.Columns.Add(new DataGridViewTextBoxColumn
        {
            Name = "colReservationStatus",
            HeaderText = "Durum",
            FillWeight = 70
        });

        tab.Controls.Add(_gridReservations);
        tab.Controls.Add(toolbar);
    }




    private void OpenAddSessionDialog()
    {
        var plays = _adminService.GetAllPlays();
        var halls = _adminService.GetAllHalls();

        if (plays.Count == 0)
        {
            MessageBox.Show("Önce sisteme bir oyun eklemelisiniz.");
            return;
        }

        if (halls.Count == 0)
        {
            MessageBox.Show("Sistemde kayıtlı salon bulunamadı.");
            return;
        }

        var dialog = new Form
        {
            Text = "Yeni Seans Ekle",
            Size = new Size(430, 430),
            StartPosition = FormStartPosition.CenterParent,
            FormBorderStyle = FormBorderStyle.FixedDialog,
            MaximizeBox = false,
            MinimizeBox = false,
            BackColor = Ui.Pale
        };

        var lblPlay = new Label
        {
            Text = "Tiyatro Oyunu:",
            Location = new Point(30, 30),
            AutoSize = true
        };

        var cmbPlay = new ComboBox
        {
            Location = new Point(160, 25),
            Size = new Size(220, 30),
            DropDownStyle = ComboBoxStyle.DropDownList,
            DataSource = plays,
            DisplayMember = "Title",
            ValueMember = "Id"
        };

        var lblHall = new Label
        {
            Text = "Salon:",
            Location = new Point(30, 85),
            AutoSize = true
        };

        var cmbHall = new ComboBox
        {
            Location = new Point(160, 80),
            Size = new Size(220, 30),
            DropDownStyle = ComboBoxStyle.DropDownList,
            DataSource = halls,
            DisplayMember = "Value",
            ValueMember = "Key"
        };

        var lblDate = new Label
        {
            Text = "Tarih:",
            Location = new Point(30, 140),
            AutoSize = true
        };

        var dateSession = new DateTimePicker
        {
            Location = new Point(160, 135),
            Size = new Size(220, 30),
            Format = DateTimePickerFormat.Short,
            MinDate = DateTime.Today
        };

        var lblTime = new Label
        {
            Text = "Saat:",
            Location = new Point(30, 195),
            AutoSize = true
        };

        var timeSession = new DateTimePicker
        {
            Location = new Point(160, 190),
            Size = new Size(220, 30),
            Format = DateTimePickerFormat.Time,
            ShowUpDown = true
        };

        var lblPrice = new Label
        {
            Text = "Bilet Fiyatı (TL):",
            Location = new Point(30, 250),
            AutoSize = true
        };

        var numPrice = new NumericUpDown
        {
            Location = new Point(160, 245),
            Size = new Size(220, 30),
            Minimum = 1,
            Maximum = 100000,
            Value = 100,
            DecimalPlaces = 2
        };

        var btnSave = Ui.Button("Seansı Kaydet");
        btnSave.Location = new Point(160, 310);
        btnSave.Size = new Size(220, 40);
        btnSave.BackColor = Ui.Green;
        btnSave.ForeColor = Color.White;

        btnSave.Click += (s, e) =>
        {
            try
            {
                var session = new Session
                {
                    PlayId = Convert.ToInt32(cmbPlay.SelectedValue),
                    HallId = Convert.ToInt32(cmbHall.SelectedValue),
                    StartsAt = dateSession.Value.Date + timeSession.Value.TimeOfDay,
                    TicketPrice = numPrice.Value
                };

                if (session.StartsAt <= DateTime.Now)
                {
                    MessageBox.Show("Seans tarihi ve saati gelecekte olmalıdır.");
                    return;
                }

                _adminService.AddSession(session);

                MessageBox.Show("Seans başarıyla eklendi!");

                dialog.DialogResult = DialogResult.OK;
                dialog.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Seans eklenirken hata oluştu:\n" + ex.Message,
                    "Hata",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        };

        dialog.Controls.Add(lblPlay);
        dialog.Controls.Add(cmbPlay);
        dialog.Controls.Add(lblHall);
        dialog.Controls.Add(cmbHall);
        dialog.Controls.Add(lblDate);
        dialog.Controls.Add(dateSession);
        dialog.Controls.Add(lblTime);
        dialog.Controls.Add(timeSession);
        dialog.Controls.Add(lblPrice);
        dialog.Controls.Add(numPrice);
        dialog.Controls.Add(btnSave);

        if (dialog.ShowDialog(this) == DialogResult.OK)
        {
            LoadSessions();
        }
    }

    private void DeleteSelectedSession()
    {
        if (_gridSessions.SelectedRows.Count == 0)
        {
            MessageBox.Show("Lütfen silmek istediğiniz seansı seçin.");
            return;
        }

        int sessionId = Convert.ToInt32(
            _gridSessions.SelectedRows[0].Cells["colSessionId"].Value
        );

        string playTitle = _gridSessions.SelectedRows[0]
            .Cells["colSessionPlay"].Value?.ToString() ?? "";

        DialogResult result = MessageBox.Show(
            $"'{playTitle}' seansını silmek istediğinize emin misiniz?",
            "Seans Silme",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Warning
        );

        if (result == DialogResult.Yes)
        {
            try
            {
                _adminService.DeleteSession(sessionId);

                MessageBox.Show("Seans başarıyla silindi.");

                LoadSessions();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Seans silinirken hata oluştu:\n" + ex.Message,
                    "Hata",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }
    }

    private void EditSelectedSession()
    {
        if (_gridSessions.SelectedRows.Count == 0)
        {
            MessageBox.Show("Lütfen düzenlemek istediğiniz seansı seçin.");
            return;
        }

        int sessionId = Convert.ToInt32(
            _gridSessions.SelectedRows[0].Cells["colSessionId"].Value
        );

        var session = _adminService.GetAllSessions()
            .FirstOrDefault(x => x.Id == sessionId);

        if (session == null)
        {
            MessageBox.Show("Seans bulunamadı.");
            return;
        }

        var plays = _adminService.GetAllPlays();
        var halls = _adminService.GetAllHalls();

        var dialog = new Form
        {
            Text = "Seans Düzenle",
            Size = new Size(430, 430),
            StartPosition = FormStartPosition.CenterParent,
            FormBorderStyle = FormBorderStyle.FixedDialog,
            MaximizeBox = false,
            MinimizeBox = false,
            BackColor = Ui.Pale
        };

        var lblPlay = new Label
        {
            Text = "Tiyatro Oyunu:",
            Location = new Point(30, 30),
            AutoSize = true
        };

        var cmbPlay = new ComboBox
        {
            Location = new Point(160, 25),
            Size = new Size(220, 30),
            DropDownStyle = ComboBoxStyle.DropDownList,
            DataSource = plays,
            DisplayMember = "Title",
            ValueMember = "Id"
        };

        cmbPlay.SelectedValue = session.PlayId;

        var lblHall = new Label
        {
            Text = "Salon:",
            Location = new Point(30, 85),
            AutoSize = true
        };

        var cmbHall = new ComboBox
        {
            Location = new Point(160, 80),
            Size = new Size(220, 30),
            DropDownStyle = ComboBoxStyle.DropDownList,
            DataSource = halls,
            DisplayMember = "Value",
            ValueMember = "Key"
        };

        cmbHall.SelectedValue = session.HallId;

        var lblDate = new Label
        {
            Text = "Tarih:",
            Location = new Point(30, 140),
            AutoSize = true
        };

        var dateSession = new DateTimePicker
        {
            Location = new Point(160, 135),
            Size = new Size(220, 30),
            Format = DateTimePickerFormat.Short,
            MinDate = DateTimePicker.MinimumDateTime,
            Value = session.StartsAt.Date
        };

        var lblTime = new Label
        {
            Text = "Saat:",
            Location = new Point(30, 195),
            AutoSize = true
        };

        var timeSession = new DateTimePicker
        {
            Location = new Point(160, 190),
            Size = new Size(220, 30),
            Format = DateTimePickerFormat.Time,
            ShowUpDown = true,
            Value = DateTime.Today.Add(session.StartsAt.TimeOfDay)
        };

        var lblPrice = new Label
        {
            Text = "Bilet Fiyatı (TL):",
            Location = new Point(30, 250),
            AutoSize = true
        };

        var numPrice = new NumericUpDown
        {
            Location = new Point(160, 245),
            Size = new Size(220, 30),
            Minimum = 1,
            Maximum = 100000,
            DecimalPlaces = 2,
            Value = Math.Min(100000, Math.Max(1, session.TicketPrice))
        };

        var btnSave = Ui.Button("Değişiklikleri Kaydet");
        btnSave.Location = new Point(160, 310);
        btnSave.Size = new Size(220, 40);
        btnSave.BackColor = Ui.Green;
        btnSave.ForeColor = Color.White;

        btnSave.Click += (s, e) =>
        {
            try
            {
                DateTime startsAt =
                    dateSession.Value.Date + timeSession.Value.TimeOfDay;

                if (startsAt <= DateTime.Now)
                {
                    MessageBox.Show("Seans tarihi ve saati gelecekte olmalıdır.");
                    return;
                }

                session.PlayId = Convert.ToInt32(cmbPlay.SelectedValue);
                session.HallId = Convert.ToInt32(cmbHall.SelectedValue);
                session.StartsAt = startsAt;
                session.TicketPrice = numPrice.Value;

                _adminService.UpdateSession(session);

                MessageBox.Show("Seans başarıyla güncellendi!");

                dialog.DialogResult = DialogResult.OK;
                dialog.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Seans güncellenirken hata oluştu:\n" + ex.Message,
                    "Hata",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        };

        dialog.Controls.Add(lblPlay);
        dialog.Controls.Add(cmbPlay);
        dialog.Controls.Add(lblHall);
        dialog.Controls.Add(cmbHall);
        dialog.Controls.Add(lblDate);
        dialog.Controls.Add(dateSession);
        dialog.Controls.Add(lblTime);
        dialog.Controls.Add(timeSession);
        dialog.Controls.Add(lblPrice);
        dialog.Controls.Add(numPrice);
        dialog.Controls.Add(btnSave);

        if (dialog.ShowDialog(this) == DialogResult.OK)
        {
            LoadSessions();
        }
    }


    private void BuildUsersTab(TabPage tab)
    {
        var toolbar = new Panel { Dock = DockStyle.Top, Height = 58, BackColor = Color.White, Padding = new Padding(15, 10, 15, 10) };
        toolbar.Controls.Add(new Label { Height = 1, Dock = DockStyle.Bottom, BackColor = Color.FromArgb(220, 230, 215) });

        var btnRefreshUsers = new Button
        {
            Text = "⟳  Yenile",
            Location = new Point(15, 10),
            Size = new Size(95, 36),
            BackColor = Ui.Green,
            ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat,
            Font = new Font("Segoe UI", 9.5f, FontStyle.Bold),
            Cursor = Cursors.Hand,
            TextAlign = ContentAlignment.MiddleCenter
        };
        btnRefreshUsers.FlatAppearance.BorderSize = 0;
        btnRefreshUsers.Click += (s, e) => LoadUsers();
        toolbar.Controls.Add(btnRefreshUsers);

        var btnDeleteUser = new Button
        {
            Text = "✕  Kullanıcıyı Sil",
            Location = new Point(120, 10),
            Size = new Size(160, 36),
            BackColor = Color.FromArgb(215, 85, 85),
            ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat,
            Font = new Font("Segoe UI", 9.5f, FontStyle.Bold),
            Cursor = Cursors.Hand,
            TextAlign = ContentAlignment.MiddleCenter
        };
        btnDeleteUser.FlatAppearance.BorderSize = 0;
        btnDeleteUser.Click += (s, e) => DeleteSelectedUser();
        toolbar.Controls.Add(btnDeleteUser);

        var btnEditUser = new Button
        {
            Text = "✎  Kullanıcıyı Düzenle",
            Location = new Point(290, 10),
            Size = new Size(205, 36),
            BackColor = Color.FromArgb(90, 130, 170),
            ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat,
            Font = new Font("Segoe UI", 9.5f, FontStyle.Bold),
            Cursor = Cursors.Hand,
            TextAlign = ContentAlignment.MiddleCenter
        };
        btnEditUser.FlatAppearance.BorderSize = 0;
        btnEditUser.Click += (s, e) => EditSelectedUser();
        toolbar.Controls.Add(btnEditUser);

        var btnMakeAdmin = new Button
        {
            Text = "⬆  Admin Yap",
            Location = new Point(505, 10),
            Size = new Size(125, 36),
            BackColor = Ui.Pale,
            ForeColor = Ui.Dark,
            FlatStyle = FlatStyle.Flat,
            Font = new Font("Segoe UI", 9.5f, FontStyle.Bold),
            Cursor = Cursors.Hand,
            TextAlign = ContentAlignment.MiddleCenter
        };
        btnMakeAdmin.FlatAppearance.BorderColor = Color.FromArgb(190, 205, 185);
        btnMakeAdmin.Click += (s, e) => ChangeRole("admin");
        toolbar.Controls.Add(btnMakeAdmin);

        var btnMakeCustomer = new Button
        {
            Text = "⬇  Müşteri Yap",
            Location = new Point(640, 10),
            Size = new Size(130, 36),
            BackColor = Ui.Pale,
            ForeColor = Ui.Dark,
            FlatStyle = FlatStyle.Flat,
            Font = new Font("Segoe UI", 9.5f, FontStyle.Bold),
            Cursor = Cursors.Hand,
            TextAlign = ContentAlignment.MiddleCenter
        };
        btnMakeCustomer.FlatAppearance.BorderColor = Color.FromArgb(190, 205, 185);
        btnMakeCustomer.Click += (s, e) => ChangeRole("customer");
        toolbar.Controls.Add(btnMakeCustomer);

        // Kullanıcı Arama
        var searchPanel = new Panel
        {
            Size = new Size(240, 36),
            Location = new Point(780, 10),
            BackColor = Color.White,
            BorderStyle = BorderStyle.FixedSingle
        };

        var searchIcon = new Label
        {
            Text = "🔍",
            Size = new Size(26, 26),
            Location = new Point(4, 4),
            TextAlign = ContentAlignment.MiddleCenter,
            Font = new Font("Segoe UI Emoji", 9.5f)
        };

        var txtSearchUser = new TextBox
        {
            Size = new Size(165, 24),
            Location = new Point(32, 6),
            BorderStyle = BorderStyle.None,
            Font = new Font("Segoe UI", 9.5f),
            PlaceholderText = "Kullanıcı ara..."
        };

        var btnSearchUser = new Button
        {
            Text = "⌕",
            Size = new Size(32, 28),
            Location = new Point(202, 3),
            BackColor = Ui.Green,
            ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat,
            Cursor = Cursors.Hand,
            Font = new Font("Segoe UI", 11, FontStyle.Bold),
            TextAlign = ContentAlignment.MiddleCenter,
            Padding = new Padding(0)
        };

        btnSearchUser.FlatAppearance.BorderSize = 0;

        void SearchUsers()
        {
            string search = txtSearchUser.Text.Trim();

            foreach (DataGridViewRow row in _gridUsers.Rows)
            {
                string name = row.Cells["colUserName"].Value?.ToString() ?? "";
                string email = row.Cells["colUserEmail"].Value?.ToString() ?? "";
                string role = row.Cells["colUserRole"].Value?.ToString() ?? "";

                row.Visible =
                    name.Contains(search, StringComparison.CurrentCultureIgnoreCase) ||
                    email.Contains(search, StringComparison.CurrentCultureIgnoreCase) ||
                    role.Contains(search, StringComparison.CurrentCultureIgnoreCase);
            }
        }

        btnSearchUser.Click += (s, e) => SearchUsers();
        txtSearchUser.TextChanged += (s, e) => SearchUsers();

        searchPanel.Controls.Add(searchIcon);
        searchPanel.Controls.Add(txtSearchUser);
        searchPanel.Controls.Add(btnSearchUser);

        toolbar.Controls.Add(searchPanel);
        searchPanel.BringToFront();

        tab.Controls.Add(toolbar);

        _gridUsers = CreateStyledGrid();
        _gridUsers.ColumnHeadersVisible = true;
        _gridUsers.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
        _gridUsers.ColumnHeadersHeight = 45;
        _gridUsers.EnableHeadersVisualStyles = false;
        _gridUsers.Columns.Add(new DataGridViewTextBoxColumn { Name = "colUserId", HeaderText = "ID", FillWeight = 30, DefaultCellStyle = { Alignment = DataGridViewContentAlignment.MiddleCenter } });
        _gridUsers.Columns.Add(new DataGridViewTextBoxColumn { Name = "colUserName", HeaderText = "Ad Soyad", FillWeight = 160 });
        _gridUsers.Columns.Add(new DataGridViewTextBoxColumn { Name = "colUserEmail", HeaderText = "E-posta", FillWeight = 200 });
        _gridUsers.Columns.Add(new DataGridViewTextBoxColumn { Name = "colUserRole", HeaderText = "Rol", FillWeight = 70, DefaultCellStyle = { Alignment = DataGridViewContentAlignment.MiddleCenter } });
        _gridUsers.Columns.Add(new DataGridViewTextBoxColumn { Name = "colUserDate", HeaderText = "Kayıt Tarihi", FillWeight = 110, DefaultCellStyle = { Alignment = DataGridViewContentAlignment.MiddleCenter } });

        _gridUsers.CellFormatting += (s, e) =>
        {
            if (e.ColumnIndex == _gridUsers.Columns["colUserRole"].Index && e.Value != null)
            {
                e.CellStyle.ForeColor = e.Value.ToString() == "admin" ? Color.FromArgb(99, 130, 77) : Ui.Muted;
                e.CellStyle.Font = new Font("Segoe UI", 9.5f, e.Value.ToString() == "admin" ? FontStyle.Bold : FontStyle.Regular);
            }
        };
        _gridUsers.Dock = DockStyle.None;
        _gridUsers.Location = new Point(0, toolbar.Height + 15);
        _gridUsers.Size = new Size(
            tab.ClientSize.Width,
            tab.ClientSize.Height - toolbar.Height - 15
        );

        _gridUsers.Anchor = AnchorStyles.Top |
                            AnchorStyles.Bottom |
                            AnchorStyles.Left |
                            AnchorStyles.Right;

        tab.Controls.Add(_gridUsers);
        tab.Controls.Add(toolbar);
        toolbar.BringToFront();
    }

    private static DataGridView CreateStyledGrid()
    {
        var grid = new DataGridView
        {
            Dock = DockStyle.Fill,
            ReadOnly = true,
            AllowUserToAddRows = false,
            AllowUserToDeleteRows = false,
            SelectionMode = DataGridViewSelectionMode.FullRowSelect,
            MultiSelect = false,
            BackgroundColor = Ui.Pale,
            BorderStyle = BorderStyle.None,
            CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal,
            GridColor = Color.FromArgb(220, 230, 215),
            RowHeadersVisible = false,
            ColumnHeadersVisible = true,
            ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing,
            AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
            Font = new Font("Segoe UI", 10f),
            EnableHeadersVisualStyles = false
        };

        grid.ColumnHeadersDefaultCellStyle.BackColor = Ui.Dark;
        grid.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
        grid.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10f, FontStyle.Bold);
        grid.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
        grid.ColumnHeadersHeight = 40;

        grid.DefaultCellStyle.BackColor = Color.White;
        grid.DefaultCellStyle.ForeColor = Ui.Dark;
        grid.DefaultCellStyle.SelectionBackColor = Color.FromArgb(99, 130, 77);
        grid.DefaultCellStyle.SelectionForeColor = Color.White;
        grid.DefaultCellStyle.Padding = new Padding(4, 6, 4, 6);
        grid.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(246, 251, 242);
        grid.RowTemplate.Height = 38;

        return grid;
    }

    private void LoadPlays()
    {
        _gridPlays.Rows.Clear();
        try
        {
            var plays = _adminService.GetAllPlays();
            foreach (var p in plays)
            {
                string posterStatus = string.IsNullOrWhiteSpace(p.PosterImage) ? "Yok (Varsayılan)" : "✓ Mevcut";
                _gridPlays.Rows.Add(p.Id, p.Title, p.Genre, p.DurationMinutes, p.AgeLimit, posterStatus);
            }
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Oyunlar yüklenirken hata oluştu:\n{ex.Message}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void LoadUsers()
    {
        _gridUsers.Rows.Clear();
        try
        {
            var users = _adminService.GetUsers();
            foreach (var u in users)
            {
                _gridUsers.Rows.Add(u.Id, u.FullName, u.Email, u.Role,
                    u.CreatedAt == DateTime.MinValue ? "—" : u.CreatedAt.ToString("dd.MM.yyyy HH:mm"));
            }
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Kullanıcılar yüklenirken hata oluştu:\n{ex.Message}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void DeleteSelectedPlay()
    {
        if (_gridPlays.SelectedRows.Count == 0)
        {
            MessageBox.Show("Lütfen silinecek bir oyun seçin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        var row = _gridPlays.SelectedRows[0];
        int playId = (int)row.Cells["colPlayId"].Value;
        string title = row.Cells["colPlayTitle"].Value?.ToString() ?? "";

        var confirm = MessageBox.Show($"'{title}' adlı oyunu silmek istediğinizden emin misiniz?", "Oyun Sil", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
        if (confirm != DialogResult.Yes) return;

        try
        {
            _adminService.DeletePlay(playId);
            LoadPlays();
            MessageBox.Show("Oyun başarıyla silindi.", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Silme işlemi başarısız:\n{ex.Message}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void DeleteSelectedUser()
    {
        if (_gridUsers.SelectedRows.Count == 0)
        {
            MessageBox.Show("Lütfen silinecek bir kullanıcı seçin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        var row = _gridUsers.SelectedRows[0];
        int userId = (int)row.Cells["colUserId"].Value;
        string userName = row.Cells["colUserName"].Value?.ToString() ?? "";

        if (userId == _currentAdmin.Id)
        {
            MessageBox.Show("Kendi hesabınızı silemezsiniz.", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            return;
        }

        var confirm = MessageBox.Show($"'{userName}' adlı kullanıcıyı silmek istediğinizden emin misiniz?", "Kullanıcı Sil", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
        if (confirm != DialogResult.Yes) return;

        try
        {
            _adminService.DeleteUser(userId);
            LoadUsers();
            MessageBox.Show("Kullanıcı başarıyla silindi.", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Silme işlemi başarısız:\n{ex.Message}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }


    private void EditSelectedPlay()
    {
        if (_gridPlays.SelectedRows.Count == 0)
        {
            MessageBox.Show("Lütfen düzenlemek için bir oyun seçin.",
                "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        var row = _gridPlays.SelectedRows[0];

        int playId = Convert.ToInt32(row.Cells["colPlayId"].Value);

        try
        {
            var plays = _adminService.GetAllPlays();

            Play? selectedPlay = null;

            foreach (var p in plays)
            {
                if (p.Id == playId)
                {
                    selectedPlay = p;
                    break;
                }
            }

            if (selectedPlay == null)
            {
                MessageBox.Show("Oyun bulunamadı!");
                return;
            }

            using var dlg = new EditPlayView(selectedPlay);

            if (dlg.ShowDialog() == DialogResult.OK &&
                dlg.UpdatedPlay != null)
            {
                _adminService.UpdatePlay(dlg.UpdatedPlay);

                LoadPlays();

                MessageBox.Show(
                    "Oyun başarıyla güncellendi!",
                    "Başarılı",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );
            }
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                "Oyun güncellenirken hata oluştu:\n" + ex.Message,
                "Hata",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error
            );
        }
    }

    private void EditSelectedUser()
    {
        if (_gridUsers.SelectedRows.Count == 0)
        {
            MessageBox.Show("Lütfen düzenlemek için bir kullanıcı seçin.",
                "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        var row = _gridUsers.SelectedRows[0];
        int userId = Convert.ToInt32(row.Cells["colUserId"].Value);

        try
        {
            var users = _adminService.GetUsers();

            User? selectedUser = null;

            foreach (var u in users)
            {
                if (u.Id == userId)
                {
                    selectedUser = u;
                    break;
                }
            }

            if (selectedUser == null)
            {
                MessageBox.Show("Kullanıcı bulunamadı!");
                return;
            }

            using var dlg = new EditUserView(selectedUser);

            if (dlg.ShowDialog() == DialogResult.OK &&
                dlg.UpdatedUser != null)
            {
                _adminService.UpdateUser(dlg.UpdatedUser);

                LoadUsers();

                MessageBox.Show(
                    "Kullanıcı başarıyla güncellendi!",
                    "Başarılı",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );
            }
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                "Kullanıcı güncellenirken hata oluştu:\n" + ex.Message,
                "Hata",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error
            );
        }
    }


    private void ChangeRole(string newRole)
    {
        if (_gridUsers.SelectedRows.Count == 0)
        {
            MessageBox.Show("Lütfen rol değiştirmek için bir kullanıcı seçin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        var row = _gridUsers.SelectedRows[0];
        int userId = (int)row.Cells["colUserId"].Value;
        string userName = row.Cells["colUserName"].Value?.ToString() ?? "";
        string currentRole = row.Cells["colUserRole"].Value?.ToString() ?? "";

        if (currentRole == newRole)
        {
            MessageBox.Show($"Kullanıcı zaten '{newRole}' rolünde.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        string roleDisplay = newRole == "admin" ? "Yönetici" : "Müşteri";
        var confirm = MessageBox.Show($"'{userName}' kullanıcısını '{roleDisplay}' rolüne almak istediğinizden emin misiniz?", "Rol Değiştir", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
        if (confirm != DialogResult.Yes) return;

        try
        {
            _adminService.UpdateUserRole(userId, newRole);
            LoadUsers();
            MessageBox.Show("Rol başarıyla güncellendi.", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Rol güncelleme başarısız:\n{ex.Message}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void OpenAddPlayDialog()
    {
        using var dlg = new AddPlayView();
        if (dlg.ShowDialog() == DialogResult.OK && dlg.NewPlay != null)
        {
            try
            {
                _adminService.AddPlay(dlg.NewPlay);
                LoadPlays();
                MessageBox.Show("Yeni oyun başarıyla eklendi!", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Oyun eklenirken hata oluştu:\n{ex.Message}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }

    private void BuildHomeTab(TabPage tab)
    {
        var title = new Label
        {
            Text = "Genel Bakış",
            Font = new Font("Segoe UI", 22, FontStyle.Bold),
            ForeColor = Ui.Dark,
            Location = new Point(25, 25),
            AutoSize = true
        };

        var subtitle = new Label
        {
            Text = "SahneO sisteminin genel istatistikleri",
            Font = new Font("Segoe UI", 10),
            ForeColor = Ui.Muted,
            Location = new Point(28, 70),
            AutoSize = true
        };

        tab.Controls.Add(title);
        tab.Controls.Add(subtitle);

        string[] names =
        {
        "Toplam Kullanıcı",
        "Toplam Tiyatro Oyunu",
        "Toplam Satılan Bilet",
        "Yaklaşan Seans"
    };

        string[] icons = { "👥", "🎭", "🎟", "🕒" };

        Color[] colors =
        {
        Ui.Green,
        Color.FromArgb(90, 130, 170),
        Color.FromArgb(180, 140, 75),
        Color.FromArgb(120, 100, 155)
    };

        _statValues = new Label[4];

        for (int i = 0; i < 4; i++)
        {
            int x = 25 + (i % 2) * 500;
            int y = 125 + (i / 2) * 190;

            var card = new Panel
            {
                Location = new Point(x, y),
                Size = new Size(460, 155),
                BackColor = Color.White
            };

            var iconBg = new Panel
            {
                Location = new Point(22, 28),
                Size = new Size(54, 54),
                BackColor = Color.FromArgb(24, colors[i])
            };

            var icon = new Label
            {
                Text = icons[i],
                Font = new Font("Segoe UI Emoji", 20),
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleCenter,
                BackColor = Color.Transparent
            };
            iconBg.Controls.Add(icon);

            var name = new Label
            {
                Text = names[i],
                Font = new Font("Segoe UI", 11, FontStyle.Bold),
                ForeColor = Ui.Muted,
                Location = new Point(92, 30),
                AutoSize = true
            };

            _statValues[i] = new Label
            {
                Text = "0",
                Font = new Font("Segoe UI", 26, FontStyle.Bold),
                ForeColor = colors[i],
                Location = new Point(92, 60),
                AutoSize = true
            };

            var accent = new Panel
            {
                Dock = DockStyle.Left,
                Width = 6,
                BackColor = colors[i]
            };

            card.Controls.Add(iconBg);
            card.Controls.Add(name);
            card.Controls.Add(_statValues[i]);
            card.Controls.Add(accent);

            tab.Controls.Add(card);
        }

        var btnRefresh = Ui.Button("⟳  İstatistikleri Yenile");
        btnRefresh.BackColor = Ui.Green;
        btnRefresh.ForeColor = Color.White;
        btnRefresh.Location = new Point(25, 530);
        btnRefresh.Size = new Size(200, 40);
        btnRefresh.Click += (s, e) => LoadDashboard();

        tab.Controls.Add(btnRefresh);
    }

    private void LoadDashboard()
    {
        try
        {
            var stats = _adminService.GetDashboardStats();

            _statValues[0].Text = stats.TotalUsers.ToString();
            _statValues[1].Text = stats.TotalPlays.ToString();
            _statValues[2].Text = stats.SoldTickets.ToString();
            _statValues[3].Text = stats.UpcomingSessions.ToString();
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                "İstatistikler yüklenirken hata oluştu:\n" + ex.Message,
                "Hata",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error
            );
        }
    }


}
