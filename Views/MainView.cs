using System.Drawing.Drawing2D;
using SahneO.Controllers;
using SahneO.Models;
using SahneO.Services;

namespace SahneO.Views;

public partial class MainView : Form
{
    private User? _user;
    private TheatreController? _controller;

    private List<Play> _allPlays = new();

    private string _selectedCity = "Tümü";
    private string _selectedCategory = "Tümü";
    private string _selectedHall = "Tümü Mekanlar";
    private string _selectedDate = "Tümü";

    // Oyun detayları altındaki yorum alanı kontrolleri
    private Panel? _commentsSection;
    private FlowLayoutPanel? _commentsListPanel;
    private TextBox? _txtNewComment;
    private Button? _btnSendComment;

    // Visual Studio Designer için parametresiz kurucu
    public MainView()
    {
        InitializeComponent();
    }

    // Uygulama çalışırken kullanılacak kurucu
    public MainView(User user) : this()
    {
        _user = user;
        _controller = new TheatreController(new TheatreService());

        Ui.Style(this);

        // Buton stilleri
        StyleButton(btnReset, false);
        StyleButton(btnReservations, true);
        StyleButton(btnProfile, true);
        StyleButton(btnLogout, true);
        StyleButton(btnFilter, true);
        StyleButton(btnChooseSeats, true);

        // Filtre ComboBox ve Sütun Yapılandırması
        ConfigureFilters();

        contentLayout.ColumnStyles[0].SizeType = SizeType.Percent;
        contentLayout.ColumnStyles[0].Width = 63F;
        contentLayout.ColumnStyles[1].SizeType = SizeType.Percent;
        contentLayout.ColumnStyles[1].Width = 37F;

        Text = "SahneO | Ana Sayfa";
        ClientSize = new Size(1100, 760);

        lblWelcome.Text = "Merhaba, " + user.FullName;
        lblSubtitle.Text = "SahneO'da sahnenin en güzel yerini keşfet.";

        picLogo.Image = Ui.Logo;

        playsList.DisplayMember = "Title";

        // Kartların görünümü
        leftPanel.Paint += DrawCardShadow;
        rightPanel.Paint += DrawCardShadow;

        // Custom card-like draw for plays list
        playsList.DrawMode = DrawMode.OwnerDrawVariable;
        playsList.MeasureItem += (s, e) =>
        {
            e.ItemHeight = 90;
        };

        playsList.DrawItem += (s, e) =>
        {
            if (e.Index < 0 || e.Index >= playsList.Items.Count) return;
            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            var play = playsList.Items[e.Index] as Play;
            if (play == null) return;

            bool isSelected = (e.State & DrawItemState.Selected) == DrawItemState.Selected;

            // Background of whole line
            using (var bgBrush = new SolidBrush(Color.White))
            {
                g.FillRectangle(bgBrush, e.Bounds);
            }

            // Card Rectangle inside item bounds with margins
            var cardRect = new Rectangle(e.Bounds.X + 8, e.Bounds.Y + 4, e.Bounds.Width - 16, e.Bounds.Height - 8);
            if (cardRect.Width <= 10 || cardRect.Height <= 10) return;

            int radius = 10;
            using var path = Ui.CreateRoundedRectangle(cardRect, radius);

            // Card background & border
            Color cardBg = isSelected ? Color.FromArgb(240, 248, 235) : Color.FromArgb(248, 250, 247);
            Color borderColor = isSelected ? Color.FromArgb(112, 151, 91) : Color.FromArgb(224, 232, 220);
            float borderWidth = isSelected ? 1.8f : 1f;

            using (var cardBrush = new SolidBrush(cardBg))
            {
                g.FillPath(cardBrush, path);
            }

            using (var borderPen = new Pen(borderColor, borderWidth))
            {
                g.DrawPath(borderPen, path);
            }

            // Poster image or icon box (dikey afiş oranı ~ 55x70)
            int posterW = 56;
            int posterH = cardRect.Height - 12;
            var posterRect = new Rectangle(cardRect.X + 6, cardRect.Y + 6, posterW, posterH);
            using var posterPath = Ui.CreateRoundedRectangle(posterRect, 8);

            bool imageDrawn = false;
            if (!string.IsNullOrWhiteSpace(play.PosterImage) && File.Exists(play.PosterImage))
            {
                try
                {
                    using var img = Image.FromFile(play.PosterImage);
                    var oldClip = g.Clip;
                    g.SetClip(posterPath);
                    g.DrawImage(img, posterRect);
                    g.Clip = oldClip;
                    imageDrawn = true;
                }
                catch { }
            }

            if (!imageDrawn)
            {
                Color iconBg = isSelected ? Color.FromArgb(112, 151, 91) : Color.FromArgb(230, 238, 226);
                using (var iconBgBrush = new SolidBrush(iconBg))
                {
                    g.FillPath(iconBgBrush, posterPath);
                }
                using var iconFont = new Font("Segoe UI Emoji", 16F, FontStyle.Regular);
                using var iconBrush = new SolidBrush(isSelected ? Color.White : Color.FromArgb(99, 130, 77));
                using var sfCenter = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };
                g.DrawString("🎭", iconFont, iconBrush, posterRect, sfCenter);
            }

            using (var posterBorder = new Pen(Color.FromArgb(210, 220, 205), 1f))
            {
                g.DrawPath(posterBorder, posterPath);
            }

            // Play Details (Title, Genre badge, Duration, Category)
            int textLeft = posterRect.Right + 12;
            int textWidth = cardRect.Right - textLeft - 8;

            // Small header "TİYATRO"
            using var headerFont = new Font("Segoe UI", 7.5F, FontStyle.Bold);
            using var headerBrush = new SolidBrush(Color.FromArgb(140, 150, 135));
            g.DrawString("TİYATRO", headerFont, headerBrush, new PointF(textLeft, cardRect.Y + 8));

            // Title
            using var titleFont = new Font("Segoe UI", 11F, FontStyle.Bold);
            using var titleBrush = new SolidBrush(isSelected ? Color.FromArgb(25, 55, 18) : Color.FromArgb(44, 57, 43));
            g.DrawString(play.Title, titleFont, titleBrush, new RectangleF(textLeft, cardRect.Y + 22, textWidth, 24));

            // Sub details: Genre badge & Duration & Age
            using var genreBadgeFont = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            using var subFont = new Font("Segoe UI", 8.5F, FontStyle.Regular);

            var genreSize = g.MeasureString(play.Genre, genreBadgeFont);
            var genreBadgeRect = new Rectangle(textLeft, cardRect.Y + 49, (int)genreSize.Width + 10, 20);
            using var badgePath = Ui.CreateRoundedRectangle(genreBadgeRect, 6);
            using (var badgeBgBrush = new SolidBrush(isSelected ? Color.FromArgb(215, 235, 205) : Color.FromArgb(235, 240, 232)))
            {
                g.FillPath(badgeBgBrush, badgePath);
            }
            using var genreTextBrush = new SolidBrush(Color.FromArgb(80, 110, 65));
            g.DrawString(play.Genre, genreBadgeFont, genreTextBrush, genreBadgeRect.X + 5, genreBadgeRect.Y + 2);

            // Duration and Age info
            int infoLeft = genreBadgeRect.Right + 8;
            string infoText = $"⏱ {play.DurationMinutes} dk   •   {play.AgeLimit}";
            using var infoBrush = new SolidBrush(Color.FromArgb(105, 115, 101));
            g.DrawString(infoText, subFont, infoBrush, new PointF(infoLeft, cardRect.Y + 51));
        };

        // Oyun seçimi
        playsList.SelectedIndexChanged += (s, e) =>
        {
            LoadSelectedPlay();
        };

        // Filtreleme
        btnFilter.Click += (s, e) =>
        {
            ApplyFilter();
        };

        // Filtreleri sıfırlama
        btnReset.Click += (s, e) =>
        {
            ResetFilters();
        };

        // Rezervasyonlarım
        btnReservations.Click += (s, e) =>
        {
            using var form = new ReservationsView(_user, _controller!);
            form.ShowDialog();
        };

        // Profilim
        btnProfile.Click += (s, e) =>
        {
            if (_user == null) return;
            using var form = new ProfileView(_user);
            form.ShowDialog();
            if (form.ProfileUpdated)
            {
                lblWelcome.Text = "Merhaba, " + _user.FullName;
            }
        };

        // Çıkış
        btnLogout.Click += (s, e) =>
        {
            Close();
        };

        // Koltuk seçimi
        btnChooseSeats.Click += (s, e) =>
        {
            OpenSeats();
        };

        InitializeCommentsSection();
        LoadPlays();
    }

    private void LoadPlays()
    {
        try
        {
            _allPlays = _controller!.GetPlays();
            ApplyFilter();
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                ex.Message,
                "SahneO",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }
    }

    private void ApplyFilter()
    {
        _selectedCity = cmbCity.SelectedItem?.ToString() ?? "Tümü";
        _selectedCategory = cmbCategory.SelectedItem?.ToString() ?? "Tümü";
        _selectedHall = cmbHall.SelectedItem?.ToString() ?? "Tümü Mekanlar";
        _selectedDate = cmbDate.SelectedItem?.ToString() ?? "Tümü";

        var filtered = _allPlays.AsEnumerable();

        // Kategori filtresi
        if (_selectedCategory != "Tümü")
        {
            filtered = filtered.Where(p =>
                p.Genre.Equals(
                    _selectedCategory,
                    StringComparison.OrdinalIgnoreCase));
        }

        // Mekan filtresi
        if (_selectedHall != "Tümü Mekanlar")
        {
            filtered = filtered.Where(p =>
            {
                try
                {
                    var sessions = _controller!.GetSessions(p.Id);

                    return sessions.Any(s =>
                        s.HallName.Equals(
                            _selectedHall,
                            StringComparison.OrdinalIgnoreCase));
                }
                catch
                {
                    return false;
                }
            });
        }

        // Tarih filtresi
        if (_selectedDate == "Bugün")
        {
            filtered = filtered.Where(p =>
            {
                try
                {
                    var sessions = _controller!.GetSessions(p.Id);

                    return sessions.Any(s =>
                        s.StartsAt.Date == DateTime.Today);
                }
                catch
                {
                    return false;
                }
            });
        }
        else if (_selectedDate == "Bu Hafta")
        {
            var end = DateTime.Today.AddDays(7);

            filtered = filtered.Where(p =>
            {
                try
                {
                    var sessions = _controller!.GetSessions(p.Id);

                    return sessions.Any(s =>
                        s.StartsAt.Date >= DateTime.Today &&
                        s.StartsAt.Date <= end);
                }
                catch
                {
                    return false;
                }
            });
        }
        else if (_selectedDate == "Bu Ay")
        {
            var end = DateTime.Today.AddDays(30);

            filtered = filtered.Where(p =>
            {
                try
                {
                    var sessions = _controller!.GetSessions(p.Id);

                    return sessions.Any(s =>
                        s.StartsAt.Date >= DateTime.Today &&
                        s.StartsAt.Date <= end);
                }
                catch
                {
                    return false;
                }
            });
        }

        // Filtrelenmiş oyunları listeye aktar
        var list = filtered.ToList();

        playsList.DataSource = null;
        playsList.DataSource = list;

        if (list.Count == 0)
        {
            txtDescription.Text =
                "Seçilen filtrelere uygun oyun veya seans bulunamadı.\r\n" +
                "Farklı bir kategori, mekan veya tarih seçmeyi deneyebilirsiniz.";

            cmbSessions.DataSource = null;
            if (_commentsListPanel != null)
                _commentsListPanel.Controls.Clear();
        }
    }

    private void ConfigureFilters()
    {
        filterLayout.Controls.Clear();
        filterLayout.ColumnCount = 5;
        filterLayout.ColumnStyles.Clear();
        filterLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 22F));
        filterLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 22F));
        filterLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 22F));
        filterLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 22F));
        filterLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 12F));

        ConfigureFilter(cmbCity, new[] { "Tümü", "İstanbul", "Ankara", "İzmir", "Bursa", "Antalya" });
        ConfigureFilter(cmbCategory, new[] {
            "Tümü",
            "Dram",
            "Komedi",
            "Müzikal Komedi",
            "Trajedi",
            "Gerilim / Psikolojik",
            "Klasik Eserler / Uyarlama",
            "Doğaçlama Tiyatro",
            "Aile"
        });
        ConfigureFilter(cmbHall, new[] { "Tümü Mekanlar", "Büyük Salon", "Küçük Salon" });
        ConfigureFilter(cmbDate, new[] { "Tümü", "Bugün", "Bu Hafta", "Bu Ay" });

        var colCity = CreateFilterColumn("📍 Şehir", cmbCity);
        var colCat = CreateFilterColumn("⊞ Kategori", cmbCategory);
        var colHall = CreateFilterColumn("🏠 Mekan", cmbHall);
        var colDate = CreateFilterColumn("📅 Tarih", cmbDate);

        filterLayout.Controls.Add(colCity, 0, 0);
        filterLayout.Controls.Add(colCat, 1, 0);
        filterLayout.Controls.Add(colHall, 2, 0);
        filterLayout.Controls.Add(colDate, 3, 0);
        filterLayout.Controls.Add(btnFilter, 4, 0);
    }

    private void ResetFilters()
    {
        cmbCity.SelectedIndex = 0;
        cmbCategory.SelectedIndex = 0;
        cmbHall.SelectedIndex = 0;
        cmbDate.SelectedIndex = 0;

        _selectedCity = "Tümü";
        _selectedCategory = "Tümü";
        _selectedHall = "Tümü Mekanlar";
        _selectedDate = "Tümü";

        LoadPlays();
    }

    private void LoadSelectedPlay()
    {
        if (playsList.SelectedItem is not Play play)
        {
            txtDescription.Text = "";
            cmbSessions.DataSource = null;
            if (_commentsListPanel != null)
                _commentsListPanel.Controls.Clear();
            return;
        }

        txtDescription.Text =
            $"{play.Title}\r\n\r\n" +
            $"Tür: {play.Genre}\r\n" +
            $"Süre: {play.DurationMinutes} dakika\r\n" +
            $"Yaş sınırı: {play.AgeLimit}\r\n\r\n" +
            $"{play.Description}";

        cmbSessions.DataSource = _controller!.GetSessions(play.Id);
        LoadPlayComments(play.Id);
    }

    private void OpenSeats()
    {
        if (cmbSessions.SelectedItem is not Session session)
        {
            MessageBox.Show(
                "Lütfen önce bir seans seçin.",
                "SahneO",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning);

            return;
        }

        if (_user == null)
            return;

        using var form = new SeatSelectionView(
            _user,
            session,
            _controller!);

        form.ShowDialog();
    }

    private void InitializeCommentsSection()
    {
        if (_commentsSection != null) return;

        _commentsSection = new Panel
        {
            Dock = DockStyle.Bottom,
            Height = 220,
            BackColor = Color.FromArgb(248, 250, 247),
            Padding = new Padding(10, 8, 10, 8)
        };

        var lblCommentsTitle = new Label
        {
            Text = "💬 Oyun Yorumları",
            Dock = DockStyle.Top,
            Height = 22,
            Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
            ForeColor = Color.FromArgb(44, 57, 43)
        };

        var inputPanel = new Panel
        {
            Dock = DockStyle.Bottom,
            Height = 36,
            Padding = new Padding(0, 4, 0, 0)
        };

        _btnSendComment = new Button
        {
            Text = "Yorum Yap",
            Dock = DockStyle.Right,
            Width = 95,
            Cursor = Cursors.Hand
        };
        StyleButton(_btnSendComment, true);

        _txtNewComment = new TextBox
        {
            Dock = DockStyle.Fill,
            PlaceholderText = "Oyun hakkındaki düşüncelerini yaz..."
        };

        _btnSendComment.Click += (s, e) => SubmitComment();
        _txtNewComment.KeyDown += (s, e) =>
        {
            if (e.KeyCode == Keys.Enter && !e.Shift)
            {
                e.SuppressKeyPress = true;
                SubmitComment();
            }
        };

        inputPanel.Controls.Add(_txtNewComment);
        inputPanel.Controls.Add(_btnSendComment);

        _commentsListPanel = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill,
            AutoScroll = true,
            FlowDirection = FlowDirection.TopDown,
            WrapContents = false,
            BackColor = Color.White,
            BorderStyle = BorderStyle.FixedSingle,
            Padding = new Padding(6)
        };

        _commentsSection.Controls.Add(_commentsListPanel);
        _commentsSection.Controls.Add(inputPanel);
        _commentsSection.Controls.Add(lblCommentsTitle);

        rightPanel.Controls.Add(_commentsSection);
    }

    private void LoadPlayComments(int playId)
    {
        if (_commentsListPanel == null || _controller == null) return;

        _commentsListPanel.SuspendLayout();
        _commentsListPanel.Controls.Clear();

        try
        {
            var comments = _controller.GetPlayComments(playId);
            if (comments.Count == 0)
            {
                var lblEmpty = new Label
                {
                    Text = "Bu oyun için henüz yorum yapılmamış. İlk yorumu sen yaz!",
                    Font = new Font("Segoe UI", 8.8F, FontStyle.Italic),
                    ForeColor = Color.Gray,
                    AutoSize = true,
                    Padding = new Padding(4, 8, 4, 8)
                };
                _commentsListPanel.Controls.Add(lblEmpty);
                _commentsListPanel.ResumeLayout();
                return;
            }

            int cardWidth = Math.Max(260, _commentsListPanel.ClientSize.Width - 25);

            foreach (var comment in comments)
            {
                var card = new Panel
                {
                    Width = cardWidth,
                    BackColor = Color.FromArgb(249, 251, 248),
                    Margin = new Padding(0, 0, 0, 6),
                    Padding = new Padding(8, 6, 8, 6),
                    BorderStyle = BorderStyle.FixedSingle
                };

                var headerPanel = new Panel
                {
                    Dock = DockStyle.Top,
                    Height = 22
                };

                var lblAuthor = new Label
                {
                    Text = $"👤 {comment.UserName}",
                    Font = new Font("Segoe UI", 8.5F, FontStyle.Bold),
                    ForeColor = Color.FromArgb(44, 57, 43),
                    Dock = DockStyle.Left,
                    AutoSize = true
                };

                var lblDate = new Label
                {
                    Text = comment.CreatedAt.ToString("dd.MM.yyyy HH:mm"),
                    Font = new Font("Segoe UI", 7.5F),
                    ForeColor = Color.Gray,
                    Dock = DockStyle.Left,
                    Padding = new Padding(8, 2, 0, 0),
                    AutoSize = true
                };

                headerPanel.Controls.Add(lblDate);
                headerPanel.Controls.Add(lblAuthor);

                bool isMyComment = (_user != null && _user.Id == comment.UserId);
                if (isMyComment)
                {
                    var btnMenu = new Button
                    {
                        Text = "⋮",
                        Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                        Dock = DockStyle.Right,
                        Width = 26,
                        Height = 22,
                        FlatStyle = FlatStyle.Flat,
                        Cursor = Cursors.Hand,
                        Margin = new Padding(0),
                        Padding = new Padding(0)
                    };
                    btnMenu.FlatAppearance.BorderSize = 0;
                    btnMenu.FlatAppearance.MouseOverBackColor = Color.FromArgb(230, 238, 226);

                    var menu = new ContextMenuStrip();
                    var editItem = menu.Items.Add("✏️ Düzenle");
                    var deleteItem = menu.Items.Add("🗑️ Sil");

                    editItem.Click += (s, e) => EditComment(comment);
                    deleteItem.Click += (s, e) => DeleteComment(comment);

                    btnMenu.Click += (s, e) =>
                    {
                        menu.Show(btnMenu, new Point(0, btnMenu.Height));
                    };

                    headerPanel.Controls.Add(btnMenu);
                }

                var lblText = new Label
                {
                    Text = comment.CommentText,
                    Font = new Font("Segoe UI", 8.8F),
                    ForeColor = Color.FromArgb(30, 30, 30),
                    Dock = DockStyle.Top,
                    AutoSize = true,
                    MaximumSize = new Size(cardWidth - 20, 0),
                    Padding = new Padding(0, 4, 0, 2)
                };

                card.Controls.Add(lblText);
                card.Controls.Add(headerPanel);
                card.Height = headerPanel.Height + lblText.PreferredHeight + 16;

                _commentsListPanel.Controls.Add(card);
            }
        }
        catch (Exception ex)
        {
            var lblError = new Label
            {
                Text = "Yorumlar yüklenemedi: " + ex.Message,
                Font = new Font("Segoe UI", 8.5F),
                ForeColor = Color.Red,
                AutoSize = true
            };
            _commentsListPanel.Controls.Add(lblError);
        }
        finally
        {
            _commentsListPanel.ResumeLayout();
        }
    }

    private void EditComment(PlayComment comment)
    {
        if (_user == null || _controller == null) return;

        using var prompt = new Form
        {
            Width = 440,
            Height = 210,
            FormBorderStyle = FormBorderStyle.FixedDialog,
            Text = "Yorumu Düzenle",
            StartPosition = FormStartPosition.CenterParent,
            MaximizeBox = false,
            MinimizeBox = false,
            BackColor = Color.FromArgb(245, 248, 242)
        };

        var lblPrompt = new Label
        {
            Left = 20,
            Top = 15,
            Width = 380,
            Height = 20,
            Text = "Yorumunuzu güncelleyin:",
            Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
            ForeColor = Color.FromArgb(44, 57, 43)
        };

        var txtEdit = new TextBox
        {
            Left = 20,
            Top = 40,
            Width = 380,
            Height = 65,
            Multiline = true,
            Font = new Font("Segoe UI", 9.5F),
            Text = comment.CommentText,
            ScrollBars = ScrollBars.Vertical
        };

        var btnSave = new Button
        {
            Text = "Kaydet",
            Left = 200,
            Top = 118,
            Width = 95,
            Height = 34,
            DialogResult = DialogResult.OK,
            BackColor = Color.FromArgb(112, 151, 91),
            ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat,
            Font = new Font("Segoe UI", 9F, FontStyle.Bold),
            Cursor = Cursors.Hand
        };
        btnSave.FlatAppearance.BorderSize = 0;

        var btnCancel = new Button
        {
            Text = "İptal",
            Left = 305,
            Top = 118,
            Width = 95,
            Height = 34,
            DialogResult = DialogResult.Cancel,
            BackColor = Color.FromArgb(220, 225, 218),
            ForeColor = Color.FromArgb(50, 50, 50),
            FlatStyle = FlatStyle.Flat,
            Font = new Font("Segoe UI", 9F),
            Cursor = Cursors.Hand
        };
        btnCancel.FlatAppearance.BorderSize = 0;

        prompt.Controls.Add(lblPrompt);
        prompt.Controls.Add(txtEdit);
        prompt.Controls.Add(btnSave);
        prompt.Controls.Add(btnCancel);
        prompt.AcceptButton = btnSave;
        prompt.CancelButton = btnCancel;

        if (prompt.ShowDialog(this) == DialogResult.OK)
        {
            string newText = txtEdit.Text.Trim();
            if (string.IsNullOrWhiteSpace(newText))
            {
                MessageBox.Show("Yorum metni boş bırakılamaz.", "SahneO", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                _controller.UpdatePlayComment(comment.Id, _user.Id, newText);
                LoadPlayComments(comment.PlayId);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Yorum güncellenirken hata oluştu:\n" + ex.Message, "SahneO", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }

    private void DeleteComment(PlayComment comment)
    {
        if (_user == null || _controller == null) return;

        var confirm = MessageBox.Show(
            "Bu yorumu silmek istediğinizden emin misiniz?",
            "Yorumu Sil",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Question);

        if (confirm == DialogResult.Yes)
        {
            try
            {
                _controller.DeletePlayComment(comment.Id, _user.Id);
                LoadPlayComments(comment.PlayId);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Yorum silinirken hata oluştu:\n" + ex.Message, "SahneO", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }

    private void SubmitComment()
    {
        if (_user == null || _controller == null) return;

        if (playsList.SelectedItem is not Play play)
        {
            MessageBox.Show("Lütfen önce yorum yapmak istediğiniz oyunu seçin.", "SahneO", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        string text = _txtNewComment?.Text.Trim() ?? "";
        if (string.IsNullOrWhiteSpace(text))
        {
            MessageBox.Show("Lütfen bir yorum metni girin.", "SahneO", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        try
        {
            _controller.AddPlayComment(play.Id, _user.Id, text);
            _txtNewComment!.Clear();
            LoadPlayComments(play.Id);
        }
        catch (Exception ex)
        {
            MessageBox.Show("Yorum kaydedilirken hata oluştu:\n" + ex.Message, "SahneO", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private static void DrawCardShadow(object? sender, PaintEventArgs e)
    {
        if (sender is not Control control ||
            control.Width < 20 ||
            control.Height < 20)
            return;

        var g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;

        using var shadowPath = Ui.CreateRoundedRectangle(
            new Rectangle(3, 5, control.Width - 7, control.Height - 8),
            12);

        using var shadowBrush = new SolidBrush(
            Color.FromArgb(18, 0, 0, 0));

        g.FillPath(shadowBrush, shadowPath);

        using var cardPath = Ui.CreateRoundedRectangle(
            new Rectangle(1, 1, control.Width - 4, control.Height - 5),
            12);

        using var cardBrush = new SolidBrush(Color.White);

        g.FillPath(cardBrush, cardPath);

        using var borderPen = new Pen(
            Color.FromArgb(220, 232, 218),
            1f);

        g.DrawPath(borderPen, cardPath);
    }

    private void contentLayout_Paint(object sender, PaintEventArgs e)
    {

    }
}