using System.Drawing.Drawing2D;
using SahneO.Controllers;
using SahneO.Models;

namespace SahneO.Views;

public class SeatSelectionView : Form
{
    private readonly User _user;
    private readonly Session _session;
    private readonly TheatreController _controller;

    private readonly HashSet<string> _reservedSeats;
    private readonly (int Rows, int SeatsPerRow) _layout;
    private readonly Dictionary<string, SeatCategoryInfo> _selectedSeats =
        new(StringComparer.OrdinalIgnoreCase);

    // Kategori tanımları ve fiyat çarpanları
    private readonly struct SeatCategoryInfo
    {
        public int Id { get; }
        public string Name { get; }
        public Color Color { get; }
        public decimal Price { get; }
        public int AvailableCount { get; }

        public SeatCategoryInfo(int id, string name, Color color, decimal price, int availableCount)
        {
            Id = id;
            Name = name;
            Color = color;
            Price = price;
            AvailableCount = availableCount;
        }
    }

    private readonly List<SeatCategoryInfo> _categories = new();

    // UI Bileşenleri
    private readonly Panel _seatMapPanel;
    private readonly Panel _rightSidebar;
    private readonly Label _lblSelectedSeatInfo;
    private readonly Label _lblTotalPrice;
    private readonly Button _btnConfirm;

    public SeatSelectionView(User user, Session session, TheatreController controller)
    {
        _user = user;
        _session = session;
        _controller = controller;

        _layout = _controller.GetHallLayout(session.HallId);
        _reservedSeats = _controller.GetReservedSeats(session.Id);

        // Kategori yapılandırması (Görseldeki gibi 5 Kategori)
        CalculateCategories();

        Ui.Style(this);
        Text = "SahneO | Koltuk Seçimi";
        ClientSize = new Size(1180, 760);
        MinimumSize = new Size(1100, 720);
        StartPosition = FormStartPosition.CenterScreen;

        // Üst Header
        var header = Ui.Header(session.PlayTitle, $"{session.StartsAt:dd MMMM yyyy, dddd HH:mm} • {session.HallName}");
        Controls.Add(header);

        // Ana Kapsayıcı (Sol: Oval Koltuk Haritası, Sağ: Bilet & Özet Paneli)
        var mainContainer = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 2,
            RowCount = 1,
            BackColor = Ui.Pale,
            Padding = new Padding(16, 12, 16, 16)
        };
        mainContainer.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 66F));
        mainContainer.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 34F));
        Controls.Add(mainContainer);
        mainContainer.BringToFront();

        // ── SOL PANEL: OVAL SALON VE KOLTUK DÜZENİ ─────────────────────────
        _seatMapPanel = new Panel
        {
            Dock = DockStyle.Fill,
            BackColor = Color.White,
            Margin = new Padding(0, 0, 10, 0),
            Padding = new Padding(12)
        };
        _seatMapPanel.Paint += DrawCardShadow;
        mainContainer.Controls.Add(_seatMapPanel, 0, 0);

        BuildSeatMap();

        // ── SAĞ PANEL: KATEGORİ FİYATLARI VE SEÇİM ÖZETİ ──────────────────
        _rightSidebar = new Panel
        {
            Dock = DockStyle.Fill,
            BackColor = Color.White,
            Margin = new Padding(10, 0, 0, 0),
            Padding = new Padding(18)
        };
        _rightSidebar.Paint += DrawCardShadow;
        mainContainer.Controls.Add(_rightSidebar, 1, 0);

        // Sağ panel içerikleri
        var rightContent = new Panel { Dock = DockStyle.Fill, BackColor = Color.White, AutoScroll = true };
        _rightSidebar.Controls.Add(rightContent);

        int ry = 0;

        // Başlık: Bilet Fiyatları
        var lblPriceHeader = new Label
        {
            Text = "Bilet Fiyatları",
            Font = new Font("Segoe UI", 12F, FontStyle.Bold),
            ForeColor = Ui.Dark,
            Location = new Point(0, ry),
            AutoSize = true
        };
        rightContent.Controls.Add(lblPriceHeader);
        ry += 32;

        // Kategori Kartları (Örnek görseldeki gibi renkli & fiyatlı)
        foreach (var cat in _categories)
        {
            var catCard = CreateCategoryCard(cat);
            catCard.Location = new Point(0, ry);
            catCard.Width = 330;
            rightContent.Controls.Add(catCard);
            ry += catCard.Height + 10;
        }

        ry += 15;

        // Seçilen Koltuk Başlığı
        var lblSelectedHeader = new Label
        {
            Text = "Seçilen Koltuk",
            Font = new Font("Segoe UI", 11F, FontStyle.Bold),
            ForeColor = Ui.Dark,
            Location = new Point(0, ry),
            AutoSize = true
        };
        rightContent.Controls.Add(lblSelectedHeader);
        ry += 28;

        // Seçilen Koltuk Bilgi Kutusu
        var selectedBox = new Panel
        {
            Location = new Point(0, ry),
            Width = 330,
            Height = 46,
            BackColor = Color.FromArgb(246, 250, 244)
        };
        selectedBox.Paint += (s, e) =>
        {
            using var p = new Pen(Color.FromArgb(220, 232, 218), 1f);
            using var rPath = Ui.CreateRoundedRectangle(new Rectangle(0, 0, selectedBox.Width - 1, selectedBox.Height - 1), 8);
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            e.Graphics.DrawPath(p, rPath);
        };

        _lblSelectedSeatInfo = new Label
        {
            Text = "Henüz koltuk seçilmedi.",
            Font = new Font("Segoe UI", 9.5F),
            ForeColor = Ui.Muted,
            Dock = DockStyle.Fill,
            TextAlign = ContentAlignment.MiddleLeft,
            Padding = new Padding(12, 0, 0, 0)
        };
        selectedBox.Controls.Add(_lblSelectedSeatInfo);
        rightContent.Controls.Add(selectedBox);
        ry += 60;

        // Toplam Tutar Alanı
        var lblTotalTitle = new Label
        {
            Text = "Toplam",
            Font = new Font("Segoe UI", 10.5F),
            ForeColor = Ui.Muted,
            Location = new Point(0, ry),
            AutoSize = true
        };
        rightContent.Controls.Add(lblTotalTitle);

        _lblTotalPrice = new Label
        {
            Text = "0,00 ₺",
            Font = new Font("Segoe UI", 16F, FontStyle.Bold),
            ForeColor = Ui.Dark,
            Location = new Point(180, ry - 6),
            Size = new Size(150, 35),
            TextAlign = ContentAlignment.MiddleRight
        };
        rightContent.Controls.Add(_lblTotalPrice);
        ry += 45;

        // Alt Bilgilendirme Notu
        var lblNote = new Label
        {
            Text = "Fiyatlara KDV ve salon hizmet bedelleri dahildir.",
            Font = new Font("Segoe UI", 8F),
            ForeColor = Ui.Muted,
            Location = new Point(0, ry),
            Width = 330,
            Height = 28
        };
        rightContent.Controls.Add(lblNote);
        ry += 35;

        // Onay Butonu
        _btnConfirm = Ui.Button("KOLTUK SEÇİNİZ");
        _btnConfirm.Location = new Point(0, ry);
        _btnConfirm.Width = 330;
        _btnConfirm.Height = 48;
        _btnConfirm.BackColor = Color.FromArgb(210, 218, 208);
        _btnConfirm.ForeColor = Color.FromArgb(120, 130, 115);
        _btnConfirm.Enabled = false;
        _btnConfirm.Click += (s, e) => ConfirmReservation();
        rightContent.Controls.Add(_btnConfirm);
    }

    private void CalculateCategories()
    {
        decimal basePrice = _session.TicketPrice > 0 ? _session.TicketPrice : 350m;

        // 5 Kategori (Görseldeki gibi: 1. Kategori en ön/orta, 5. Kategori balkon/arka)
        var rawCats = new[]
        {
            (1, "1. Kategori (Parter VIP)", Color.FromArgb(235, 115, 30), Math.Round(basePrice * 1.50m)),
            (2, "2. Kategori (Parter Ön)", Color.FromArgb(40, 120, 220), Math.Round(basePrice * 1.25m)),
            (3, "3. Kategori (Parter Arka)", Color.FromArgb(70, 175, 60), Math.Round(basePrice * 1.00m)),
            (4, "4. Kategori (1. Balkon)", Color.FromArgb(210, 30, 180), Math.Round(basePrice * 0.80m)),
            (5, "5. Kategori (2. Balkon)", Color.FromArgb(225, 200, 20), Math.Round(basePrice * 0.65m))
        };

        foreach (var c in rawCats)
        {
            int available = 0;
            for (int r = 0; r < _layout.Rows; r++)
            {
                if (GetCategoryForRow(r) == c.Item1)
                {
                    for (int col = 1; col <= _layout.SeatsPerRow; col++)
                    {
                        string code = $"{(char)('A' + r)}{col}";
                        if (!_reservedSeats.Contains(code)) available++;
                    }
                }
            }
            _categories.Add(new SeatCategoryInfo(c.Item1, c.Item2, c.Item3, c.Item4, available));
        }
    }

    private int GetCategoryForRow(int rowIndex)
    {
        int totalRows = Math.Max(1, _layout.Rows);
        double ratio = (double)rowIndex / totalRows;

        if (ratio < 0.20) return 1; // En ön %20 -> 1. Kategori (VIP)
        if (ratio < 0.40) return 2; // Ön %20-40 -> 2. Kategori
        if (ratio < 0.65) return 3; // Orta %40-65 -> 3. Kategori
        if (ratio < 0.85) return 4; // 1. Balkon -> 4. Kategori
        return 5;                   // 2. Balkon -> 5. Kategori
    }

    private SeatCategoryInfo GetCategoryInfo(int categoryId)
    {
        return _categories.FirstOrDefault(c => c.Id == categoryId);
    }

    private Panel CreateCategoryCard(SeatCategoryInfo cat)
    {
        var panel = new Panel
        {
            Height = 60,
            BackColor = Color.FromArgb(252, 254, 250),
            Cursor = Cursors.Default
        };

        panel.Paint += (s, e) =>
        {
            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            var rect = new Rectangle(1, 1, panel.Width - 3, panel.Height - 3);
            using var path = Ui.CreateRoundedRectangle(rect, 10);

            // Arka plan rengi hafif tonlu
            using (var brush = new SolidBrush(Color.FromArgb(18, cat.Color.R, cat.Color.G, cat.Color.B)))
            {
                g.FillPath(brush, path);
            }

            // Sol renkli şerit / border
            using var borderPen = new Pen(Color.FromArgb(160, cat.Color.R, cat.Color.G, cat.Color.B), 1.2f);
            g.DrawPath(borderPen, path);

            // Sol rozet çizgisi
            var badgeRect = new Rectangle(rect.X + 3, rect.Y + 8, 5, rect.Height - 16);
            using (var badgeBrush = new SolidBrush(cat.Color))
            {
                g.FillRectangle(badgeBrush, badgeRect);
            }
        };

        var lblName = new Label
        {
            Text = cat.Name,
            Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
            ForeColor = Ui.Dark,
            Location = new Point(18, 10),
            AutoSize = true
        };
        panel.Controls.Add(lblName);

        var lblAvail = new Label
        {
            Text = $"Boş Koltuk Mevcut: {cat.AvailableCount}",
            Font = new Font("Segoe UI", 8F),
            ForeColor = Ui.Muted,
            Location = new Point(18, 32),
            AutoSize = true
        };
        panel.Controls.Add(lblAvail);

        var lblPrice = new Label
        {
            Text = $"{cat.Price:N2} ₺",
            Font = new Font("Segoe UI", 11F, FontStyle.Bold),
            ForeColor = Ui.Dark,
            Location = new Point(panel.Width - 130, 16),
            Size = new Size(115, 26),
            TextAlign = ContentAlignment.MiddleRight,
            Anchor = AnchorStyles.Top | AnchorStyles.Right
        };
        panel.Controls.Add(lblPrice);

        return panel;
    }

    private void BuildSeatMap()
    {
        _seatMapPanel.Controls.Clear();

        // Üst Kavisli Sahne Alanı
        var stagePanel = new Panel
        {
            Dock = DockStyle.Top,
            Height = 52,
            BackColor = Color.White
        };
        stagePanel.Paint += (s, e) =>
        {
            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            int w = stagePanel.Width;
            int stageW = Math.Min(420, w - 80);
            int startX = (w - stageW) / 2;

            // Kavisli sahne çizimi
            var rect = new Rectangle(startX, 6, stageW, 36);
            using var path = new GraphicsPath();
            path.AddArc(rect.X, rect.Y, rect.Width, 50, 190, 160);
            path.AddLine(rect.Right - 15, rect.Bottom, rect.X + 15, rect.Bottom);
            path.CloseFigure();

            using var stageBrush = new SolidBrush(Color.FromArgb(200, 210, 195));
            g.FillPath(stageBrush, path);

            using var textBrush = new SolidBrush(Color.White);
            using var font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            using var sf = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };
            g.DrawString("S A H N E", font, textBrush, new RectangleF(startX, 10, stageW, 28), sf);
        };
        _seatMapPanel.Controls.Add(stagePanel);

        // Alt Legend (Lejant) Paneli
        var legendPanel = new Panel
        {
            Dock = DockStyle.Bottom,
            Height = 44,
            BackColor = Color.White
        };
        legendPanel.Paint += DrawLegend;
        _seatMapPanel.Controls.Add(legendPanel);

        // Orta Koltuk Alanı (Oval yay şeklinde hesaplanan butonlar)
        var seatContainer = new Panel
        {
            Dock = DockStyle.Fill,
            BackColor = Color.White,
            AutoScroll = true
        };
        _seatMapPanel.Controls.Add(seatContainer);
        seatContainer.BringToFront();

        int totalRows = _layout.Rows;
        int totalCols = _layout.SeatsPerRow;

        int seatSize = 28;
        int rowGap = 34;

        int centerX = 360;
        int startY = 20;

        for (int r = 0; r < totalRows; r++)
        {
            int catId = GetCategoryForRow(r);
            var catInfo = GetCategoryInfo(catId);

            // Her sıra sahneye doğru hafif bir yay çizer (parabolik eğrilik)
            double curveStrength = 0.045 + (r * 0.003); // arkaya doğru yay açılır
            int rowWidth = totalCols * (seatSize + 6);
            int rowStartX = centerX - (rowWidth / 2);

            // Sıra etiketi (Sol ve Sağ: A, B, C...)
            string rowLetter = ((char)('A' + r)).ToString();

            var lblRowL = new Label
            {
                Text = rowLetter,
                Font = new Font("Segoe UI", 8F, FontStyle.Bold),
                ForeColor = Ui.Muted,
                Size = new Size(18, seatSize),
                Location = new Point(Math.Max(10, rowStartX - 28), startY + (r * rowGap) + 4),
                TextAlign = ContentAlignment.MiddleCenter
            };
            seatContainer.Controls.Add(lblRowL);

            for (int c = 1; c <= totalCols; c++)
            {
                string code = $"{rowLetter}{c}";
                bool isTaken = _reservedSeats.Contains(code);

                // Oval kavis hesaplaması: Merkeze yaklaştıkça koltuk sahneye doğru kavislenir
                double distFromCenter = (c - 1) - (totalCols / 2.0);
                int curveOffsetY = (int)(Math.Pow(distFromCenter, 2) * curveStrength * 4);

                int x = rowStartX + ((c - 1) * (seatSize + 6));
                int y = startY + (r * rowGap) + curveOffsetY;

                var btnSeat = new Button
                {
                    Text = c.ToString(),
                    Size = new Size(seatSize, seatSize),
                    Location = new Point(x, y),
                    FlatStyle = FlatStyle.Flat,
                    Font = new Font("Segoe UI", 7.5F, FontStyle.Bold),
                    Cursor = isTaken ? Cursors.No : Cursors.Hand,
                    Enabled = !isTaken,
                    Tag = new Tuple<string, SeatCategoryInfo>(code, catInfo)
                };

                btnSeat.FlatAppearance.BorderSize = 0;

                if (isTaken)
                {
                    btnSeat.BackColor = Color.FromArgb(220, 224, 218);
                    btnSeat.ForeColor = Color.FromArgb(160, 165, 155);
                }
                else
                {
                    btnSeat.BackColor = catInfo.Color;
                    btnSeat.ForeColor = Color.White;
                }

                // Koltuk Tıklama Olayı
                btnSeat.Click += (s, e) =>
                {
                    SelectSeat(btnSeat, code, catInfo);
                };

                seatContainer.Controls.Add(btnSeat);
            }
        }
    }


    private void SelectSeat(
        Button clickedBtn,
        string seatCode,
        SeatCategoryInfo catInfo)
    {
        // Koltuk zaten seçilmişse seçimden çıkar.
        if (_selectedSeats.ContainsKey(seatCode))
        {
            _selectedSeats.Remove(seatCode);

            clickedBtn.BackColor = catInfo.Color;
            clickedBtn.ForeColor = Color.White;
        }
        else
        {
            // Yeni koltuğu seç.
            _selectedSeats.Add(seatCode, catInfo);

            clickedBtn.BackColor = Color.FromArgb(245, 185, 30);
            clickedBtn.ForeColor = Color.Black;
        }

        UpdateSelectionSummary();
    }

    private void UpdateSelectionSummary()
    {
        if (_selectedSeats.Count == 0)
        {
            _lblSelectedSeatInfo.Text = "Henüz koltuk seçilmedi.";
            _lblSelectedSeatInfo.ForeColor = Ui.Muted;

            _lblTotalPrice.Text = "0,00 ₺";

            _btnConfirm.Enabled = false;
            _btnConfirm.BackColor = Color.FromArgb(210, 218, 208);
            _btnConfirm.ForeColor = Color.FromArgb(120, 130, 115);
            _btnConfirm.Text = "KOLTUK SEÇİNİZ";

            return;
        }

        var selectedCodes = string.Join(", ", _selectedSeats.Keys);

        decimal total = _selectedSeats.Values.Sum(x => x.Price);

        _lblSelectedSeatInfo.Text =
            $"{_selectedSeats.Count} koltuk: {selectedCodes}";

        _lblSelectedSeatInfo.ForeColor = Ui.Dark;

        _lblTotalPrice.Text = $"{total:N2} ₺";

        _btnConfirm.Enabled = true;
        _btnConfirm.BackColor = Ui.Green;
        _btnConfirm.ForeColor = Color.White;
        _btnConfirm.Text = "REZERVASYONU ONAYLA";
    }



    private void ConfirmReservation()
    {
        if (_selectedSeats.Count == 0)
        {
            MessageBox.Show(
                "Lütfen önce koltuk seçiniz.",
                "Uyarı",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning);

            return;
        }

        decimal total = _selectedSeats.Values.Sum(x => x.Price);

        string seatDetails = string.Join(
            "\r\n",
            _selectedSeats.Select(x =>
                $"{x.Key} - {x.Value.Name}: {x.Value.Price:N2} ₺"));

        var confirm = MessageBox.Show(
            $"Oyun: {_session.PlayTitle}\r\n" +
            $"Tarih: {_session.StartsAt:dd.MM.yyyy HH:mm}\r\n\r\n" +
            $"Seçilen Koltuklar:\r\n{seatDetails}\r\n\r\n" +
            $"Toplam Tutar: {total:N2} ₺\r\n\r\n" +
            "Rezervasyonunuzu onaylıyor musunuz?",

            "Rezervasyon Onayı",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Question);

        if (confirm != DialogResult.Yes)
            return;

        try
        {
            var seatPrices = _selectedSeats.ToDictionary(
                x => x.Key,
                x => x.Value.Price,
                StringComparer.OrdinalIgnoreCase);

            _controller.Reserve(
                _user.Id,
                _session,
                seatPrices);

            MessageBox.Show(
                $"{seatPrices.Count} adet biletiniz başarıyla rezerve edildi!\n" +
                $"Toplam: {total:N2} ₺",
                "Başarılı",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);

            Close();
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                "Rezervasyon işlemi başarısız:\n" + ex.Message,
                "Hata",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }
    }


    private void DrawLegend(object? sender, PaintEventArgs e)
    {
        var g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;

        int x = 25;
        int y = 14;

        // 1. Kategori - 5. Kategori Renk Noktaları
        foreach (var cat in _categories)
        {
            using (var b = new SolidBrush(cat.Color))
            {
                g.FillEllipse(b, x, y + 1, 12, 12);
            }
            using var font = new Font("Segoe UI", 8F);
            using var textBrush = new SolidBrush(Ui.Dark);
            string txt = $"{cat.Id}. Kat.";
            g.DrawString(txt, font, textBrush, x + 16, y);
            x += 75;
        }

        // Seçilen (Sarı)
        using (var b = new SolidBrush(Color.FromArgb(245, 185, 30)))
        {
            g.FillEllipse(b, x, y + 1, 12, 12);
        }
        using (var font = new Font("Segoe UI", 8F))
        using (var textBrush = new SolidBrush(Ui.Dark))
        {
            g.DrawString("Seçilen", font, textBrush, x + 16, y);
        }
        x += 75;

        // Dolu (Gri)
        using (var b = new SolidBrush(Color.FromArgb(220, 224, 218)))
        {
            g.FillEllipse(b, x, y + 1, 12, 12);
        }
        using (var font = new Font("Segoe UI", 8F))
        using (var textBrush = new SolidBrush(Ui.Muted))
        {
            g.DrawString("Dolu", font, textBrush, x + 16, y);
        }
    }

    private static void DrawCardShadow(object? sender, PaintEventArgs e)
    {
        if (sender is not Control c || c.Width < 20 || c.Height < 20) return;
        var g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;

        using var shadowPath = Ui.CreateRoundedRectangle(new Rectangle(2, 4, c.Width - 5, c.Height - 6), 12);
        using var shadowBrush = new SolidBrush(Color.FromArgb(16, 0, 0, 0));
        g.FillPath(shadowBrush, shadowPath);

        using var cardPath = Ui.CreateRoundedRectangle(new Rectangle(1, 1, c.Width - 4, c.Height - 5), 12);
        using var borderPen = new Pen(Color.FromArgb(220, 230, 218), 1f);
        g.DrawPath(borderPen, cardPath);
    }
}
