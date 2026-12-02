using SahneO.Controllers;
using SahneO.Services;

namespace SahneO.Views;

public class ForgotPasswordView : Form
{
    private readonly AuthController _controller;
    private readonly EmailService _emailService = new();

    private string? _generatedCode;
    private string? _verifiedEmail;
    private DateTime _codeExpiresAt;
    private bool _isCodeUsed;

    public ForgotPasswordView(AuthController controller)
    {
        _controller = controller;
        Ui.Style(this);
        Text = "SahneO | Şifre Sıfırlama";
        ClientSize = new Size(520, 560);
        StartPosition = FormStartPosition.CenterParent;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;

        var card = new Panel
        {
            BackColor = Color.White,
            Size = new Size(440, 490),
            Location = new Point(40, 35)
        };
        Controls.Add(card);

        var title = Ui.Label("Şifremi Unuttum", 17, true);
        title.ForeColor = ColorTranslator.FromHtml("#63824D");
        title.Location = new Point(40, 25);
        card.Controls.Add(title);

        var subtitle = Ui.Label("Kayıtlı e-posta adresinize tek kullanımlık kod gönderilir.", 9);
        subtitle.ForeColor = Ui.Muted;
        subtitle.Location = new Point(40, 58);
        card.Controls.Add(subtitle);

        // 1. Aşama: E-posta Girişi ve Kod Gönderme
        var emailLbl = Ui.Label("Kayıtlı E-posta Adresi");
        emailLbl.ForeColor = Ui.Muted;
        emailLbl.Location = new Point(40, 92);
        card.Controls.Add(emailLbl);

        var emailBox = Ui.TextBox();
        emailBox.Location = new Point(40, 116);
        emailBox.Width = 245;
        card.Controls.Add(emailBox);

        var sendCodeBtn = Ui.Button("Kod Gönder");
        sendCodeBtn.Location = new Point(295, 115);
        sendCodeBtn.Size = new Size(105, 32);
        card.Controls.Add(sendCodeBtn);

        // 2. Aşama: Kod ve Yeni Şifre Alanları
        var codeLbl = Ui.Label("6 Haneli Doğrulama Kodu (10 dk geçerli)");
        codeLbl.ForeColor = Ui.Muted;
        codeLbl.Location = new Point(40, 165);
        card.Controls.Add(codeLbl);

        var codeBox = Ui.TextBox();
        codeBox.Location = new Point(40, 189);
        codeBox.Width = 360;
        codeBox.Enabled = false;
        card.Controls.Add(codeBox);

        var newPassLbl = Ui.Label("Yeni Şifre");
        newPassLbl.ForeColor = Ui.Muted;
        newPassLbl.Location = new Point(40, 232);
        card.Controls.Add(newPassLbl);

        var newPassBox = Ui.TextBox(true);
        newPassBox.Location = new Point(40, 256);
        newPassBox.Width = 360;
        newPassBox.Enabled = false;
        card.Controls.Add(newPassBox);

        var confirmPassLbl = Ui.Label("Yeni Şifre (Tekrar)");
        confirmPassLbl.ForeColor = Ui.Muted;
        confirmPassLbl.Location = new Point(40, 299);
        card.Controls.Add(confirmPassLbl);

        var confirmPassBox = Ui.TextBox(true);
        confirmPassBox.Location = new Point(40, 323);
        confirmPassBox.Width = 360;
        confirmPassBox.Enabled = false;
        card.Controls.Add(confirmPassBox);

        var resetBtn = Ui.Button("Şifreyi Güncelle");
        resetBtn.Location = new Point(40, 372);
        resetBtn.Size = new Size(360, 42);
        resetBtn.Enabled = false;
        card.Controls.Add(resetBtn);

        var statusLbl = new Label
        {
            Font = new Font("Segoe UI", 9f, FontStyle.Bold),
            Location = new Point(40, 422),
            Size = new Size(360, 48),
            TextAlign = ContentAlignment.MiddleCenter
        };
        card.Controls.Add(statusLbl);

        sendCodeBtn.Click += (s, e) =>
        {
            statusLbl.Text = "";
            var targetEmail = emailBox.Text.Trim();
            if (string.IsNullOrWhiteSpace(targetEmail))
            {
                statusLbl.ForeColor = Color.Crimson;
                statusLbl.Text = "Lütfen e-posta adresinizi giriniz.";
                return;
            }

            try
            {
                var (exists, fullName) = _controller.GetUserByEmail(targetEmail);
                if (!exists)
                {
                    statusLbl.ForeColor = Color.Crimson;
                    statusLbl.Text = "Bu e-posta adresi sistemde kayıtlı değil.";
                    return;
                }

                _generatedCode = Random.Shared.Next(100000, 999999).ToString();
                _verifiedEmail = targetEmail;
                _codeExpiresAt = DateTime.Now.AddMinutes(10);
                _isCodeUsed = false;

                if (EmailService.IsConfigured)
                {
                    _emailService.SendPasswordResetCode(targetEmail, fullName, _generatedCode);
                    statusLbl.ForeColor = Color.SeaGreen;
                    statusLbl.Text = "Doğrulama kodu e-posta adresinize gönderildi.";
                }
                else
                {
                    statusLbl.ForeColor = Color.SeaGreen;
                    statusLbl.Text = $"Doğrulama kodu oluşturuldu (10 dk geçerli).";
                    MessageBox.Show(
                        $"SMTP ayarları henüz girilmediği için test kodu ekranda gösterilmektedir:\n\nTek Kullanımlık Kodunuz: {_generatedCode}\nGeçerlilik Süresi: 10 Dakika",
                        "Doğrulama Kodu",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                }

                codeBox.Enabled = true;
                newPassBox.Enabled = true;
                confirmPassBox.Enabled = true;
                resetBtn.Enabled = true;
                codeBox.Focus();
            }
            catch (Exception ex)
            {
                statusLbl.ForeColor = Color.Crimson;
                statusLbl.Text = "Hata: " + ex.Message;
            }
        };

        resetBtn.Click += (s, e) =>
        {
            statusLbl.Text = "";

            if (_isCodeUsed || string.IsNullOrEmpty(_generatedCode) || string.IsNullOrEmpty(_verifiedEmail))
            {
                statusLbl.ForeColor = Color.Crimson;
                statusLbl.Text = "Geçersiz işlem. Lütfen yeniden doğrulama kodu isteyin.";
                return;
            }

            if (DateTime.Now > _codeExpiresAt)
            {
                statusLbl.ForeColor = Color.Crimson;
                statusLbl.Text = "Doğrulama kodunun 10 dakikalık süresi doldu. Yeni kod isteyin.";
                return;
            }

            if (codeBox.Text.Trim() != _generatedCode)
            {
                statusLbl.ForeColor = Color.Crimson;
                statusLbl.Text = "Girdiğiniz doğrulama kodu hatalı.";
                return;
            }

            if (string.IsNullOrWhiteSpace(newPassBox.Text) || newPassBox.Text.Length < 4)
            {
                statusLbl.ForeColor = Color.Crimson;
                statusLbl.Text = "Yeni şifre en az 4 karakter olmalıdır.";
                return;
            }

            if (newPassBox.Text != confirmPassBox.Text)
            {
                statusLbl.ForeColor = Color.Crimson;
                statusLbl.Text = "Girilen yeni şifreler birbiriyle uyuşmuyor.";
                return;
            }

            try
            {
                _controller.ResetPasswordByEmail(_verifiedEmail, newPassBox.Text);
                _isCodeUsed = true; // Tek kullanımlık kuralı

                MessageBox.Show(
                    "Şifreniz başarıyla güncellendi! Yeni şifrenizle giriş yapabilirsiniz.",
                    "Şifre Güncellendi",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
                Close();
            }
            catch (Exception ex)
            {
                statusLbl.ForeColor = Color.Crimson;
                statusLbl.Text = "Güncelleme hatası: " + ex.Message;
            }
        };
    }
}