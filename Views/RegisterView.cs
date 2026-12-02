using SahneO.Controllers;
using System.Text.RegularExpressions;

namespace SahneO.Views;

public class RegisterView : Form
{
    public RegisterView(AuthController controller)
    {
        Ui.Style(this);
        MinimumSize = new Size(480, 760);
        ClientSize = new Size(480, 760);
        Text = "SahneO | Kayıt";

        var panel = new Panel
        {
            Dock = DockStyle.Fill,
            Padding = new Padding(35),
            BackColor = Color.White,
            AutoScroll = true
        };
        Controls.Add(panel);
        panel.BringToFront();

        Controls.Add(Ui.Header("Kayıt Ol", "SahneO dünyasına katılın."));

        // 1. Aşama & 2. Aşama: Kayıt Alanları
        var name = Ui.TextBox();
        var email = Ui.TextBox();

        var birthDate = new DateTimePicker
        {
            Format = DateTimePickerFormat.Short,
            MaxDate = DateTime.Today,
            Value = new DateTime(2000, 1, 1),
            Font = new Font("Segoe UI", 10F)
        };

        var gender = new ComboBox
        {
            DropDownStyle = ComboBoxStyle.DropDownList,
            Font = new Font("Segoe UI", 10F)
        };
        gender.Items.AddRange(new object[] { "Seçiniz...", "Kadın", "Erkek", "Belirtmek istemiyorum" });
        gender.SelectedIndex = 0;

        var location = Ui.TextBox();
        var phone = Ui.TextBox();
        phone.MaxLength = 11;
        phone.PlaceholderText = "05XXXXXXXXX";

        var pass = Ui.TextBox(true);
        var confirm = Ui.TextBox(true);

        (string label, Control ctrl)[] fields =
        {
            ("Ad Soyad *", name),
            ("E-posta *", email),
            ("Doğum Tarihi *", birthDate),
            ("Cinsiyet *", gender),
            ("Konum (Şehir) *", location),
            ("Cep Telefonu *", phone),
            ("Şifre *", pass),
            ("Şifre Tekrar *", confirm)
        };

        int y = 16;
        foreach (var (label, ctrl) in fields)
        {
            var l = Ui.Label(label);
            l.Location = new Point(35, y);
            panel.Controls.Add(l);

            ctrl.Location = new Point(35, y + 23);
            ctrl.Width = 370;
            panel.Controls.Add(ctrl);

            y += 64;
        }

        var save = Ui.Button("Hesap Oluştur");
        save.Location = new Point(35, y + 8);
        save.Width = 370;
        panel.Controls.Add(save);

        save.Click += (s, e) =>
        {
            try
            {
                // 4. Aşama: Zorunlu alanların boş bırakılmasının engellenmesi
                if (string.IsNullOrWhiteSpace(name.Text) ||
                    string.IsNullOrWhiteSpace(email.Text) ||
                    gender.SelectedIndex <= 0 ||
                    string.IsNullOrWhiteSpace(location.Text) ||
                    string.IsNullOrWhiteSpace(phone.Text) ||
                    string.IsNullOrWhiteSpace(pass.Text) ||
                    string.IsNullOrWhiteSpace(confirm.Text))
                {
                    MessageBox.Show("Lütfen tüm zorunlu alanları doldurun.", "Eksik Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // 4. Aşama: E-posta format doğrulaması
                string trimmedEmail = email.Text.Trim();
                if (!Regex.IsMatch(trimmedEmail, @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
                {
                    MessageBox.Show("Lütfen geçerli bir e-posta adresi girin.", "Geçersiz E-posta", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // 4. Aşama: Doğum tarihi doğrulaması
                if (birthDate.Value.Date >= DateTime.Today)
                {
                    MessageBox.Show("Doğum tarihi bugünden eski bir tarih olmalıdır.", "Geçersiz Tarih", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // 4. Aşama: Cep telefonu doğrulaması (05XXXXXXXXX)
                string cleanPhone = phone.Text.Trim().Replace(" ", "");
                if (!Regex.IsMatch(cleanPhone, @"^05\d{9}$"))
                {
                    MessageBox.Show("Cep telefonu 05 ile başlayan 11 haneli rakamlardan oluşmalıdır (Örn: 05551234567).", "Geçersiz Telefon", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // 4. Aşama: Şifre uzunluk kontrolü
                if (pass.Text.Length < 6)
                {
                    MessageBox.Show("Şifre en az 6 karakter olmalıdır.", "Zayıf Şifre", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // 2. Aşama: Şifre tekrar eşleşme kontrolü
                if (pass.Text != confirm.Text)
                {
                    MessageBox.Show("Girilen şifreler birbiriyle eşleşmiyor.", "Şifre Uyuşmazlığı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // 3. Aşama & 5. Aşama: Kayıt işlemi ve başarılı bilgilendirme mesajı
                controller.Register(name.Text.Trim(), trimmedEmail, pass.Text);
                MessageBox.Show("Hesabınız başarıyla oluşturuldu.", "Kayıt Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                Close();
            }
            catch (Exception ex)
            {
                // 3. Aşama & 5. Aşama: Aynı e-posta veya başarısız kayıt bilgilendirme mesajı
                if (ex.Message.Contains("Duplicate", StringComparison.OrdinalIgnoreCase))
                {
                    MessageBox.Show("Bu e-posta adresi ile daha önce hesap oluşturulmuş. Lütfen farklı bir e-posta girin.", "Kayıt Başarısız", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                else
                {
                    MessageBox.Show("Kayıt işlemi başarısız: " + ex.Message, "Kayıt Hatası", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        };
    }
}