using SahneO.Controllers;
using SahneO.Models;
using SahneO.Services;

namespace SahneO.Views;

public class ProfileView : Form
{
    private readonly User _user;
    private readonly AuthController _authController;

    private readonly TextBox _txtName;
    private readonly TextBox _txtEmail;
    private readonly TextBox _txtNewPassword;
    private readonly TextBox _txtConfirmPassword;

    public bool ProfileUpdated { get; private set; }

    public ProfileView(User user)
    {
        _user = user;
        _authController = new AuthController(new AuthService());

        Ui.Style(this);
        Text = "SahneO | Profilim";
        ClientSize = new Size(520, 600);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        StartPosition = FormStartPosition.CenterParent;

        var header = Ui.Header("Profil Bilgilerim", "Hesap bilgilerinizi görüntüleyebilir ve güncelleyebilirsiniz.");
        Controls.Add(header);

        var card = new Panel
        {
            Dock = DockStyle.Fill,
            BackColor = Color.White,
            Padding = new Padding(35, 20, 35, 20)
        };
        Controls.Add(card);
        card.BringToFront();

        int y = 20;

        // Ad Soyad
        var lblName = Ui.Label("Ad Soyad", 10, true);
        lblName.Location = new Point(35, y);
        card.Controls.Add(lblName);
        y += 24;

        _txtName = Ui.TextBox();
        _txtName.Location = new Point(35, y);
        _txtName.Width = 430;
        _txtName.Text = _user.FullName;
        card.Controls.Add(_txtName);
        y += 42;

        // E-posta
        var lblEmail = Ui.Label("E-posta Adresi", 10, true);
        lblEmail.Location = new Point(35, y);
        card.Controls.Add(lblEmail);
        y += 24;

        _txtEmail = Ui.TextBox();
        _txtEmail.Location = new Point(35, y);
        _txtEmail.Width = 430;
        _txtEmail.Text = _user.Email;
        card.Controls.Add(_txtEmail);
        y += 50;

        // Şifre Değiştir Başlık & Bilgi
        var lblPassTitle = Ui.Label("Şifre Değiştir (İsteğe Bağlı)", 10, true);
        lblPassTitle.ForeColor = Ui.Pistachio;
        lblPassTitle.Location = new Point(35, y);
        card.Controls.Add(lblPassTitle);
        y += 20;

        var lblPassHint = Ui.Label("Şifrenizi değiştirmek istemiyorsanız boş bırakın.", 9);
        lblPassHint.ForeColor = Ui.Muted;
        lblPassHint.Location = new Point(35, y);
        card.Controls.Add(lblPassHint);
        y += 26;

        // Yeni Şifre
        var lblNewPass = Ui.Label("Yeni Şifre", 10, true);
        lblNewPass.Location = new Point(35, y);
        card.Controls.Add(lblNewPass);
        y += 22;

        _txtNewPassword = Ui.TextBox(true);
        _txtNewPassword.Location = new Point(35, y);
        _txtNewPassword.Width = 430;
        card.Controls.Add(_txtNewPassword);
        y += 40;

        // Yeni Şifre Tekrar
        var lblConfirmPass = Ui.Label("Yeni Şifre (Tekrar)", 10, true);
        lblConfirmPass.Location = new Point(35, y);
        card.Controls.Add(lblConfirmPass);
        y += 22;

        _txtConfirmPassword = Ui.TextBox(true);
        _txtConfirmPassword.Location = new Point(35, y);
        _txtConfirmPassword.Width = 430;
        card.Controls.Add(_txtConfirmPassword);

        // Alt Butonlar Paneli
        var bottomPanel = new Panel
        {
            Dock = DockStyle.Bottom,
            Height = 62,
            BackColor = Color.FromArgb(246, 250, 244),
            Padding = new Padding(20, 12, 20, 12)
        };
        bottomPanel.Controls.Add(new Label { Height = 1, Dock = DockStyle.Top, BackColor = Color.FromArgb(220, 230, 215) });

        var btnSave = Ui.Button("✔  Bilgileri Güncelle");
        btnSave.BackColor = Ui.Green;
        btnSave.ForeColor = Color.White;
        btnSave.Location = new Point(bottomPanel.Width - 190, 13);
        btnSave.Height = 36;
        btnSave.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        btnSave.Click += (s, e) => SaveProfile();
        bottomPanel.Controls.Add(btnSave);

        var btnCancel = Ui.Button("Kapat");
        btnCancel.BackColor = Ui.Pale;
        btnCancel.ForeColor = Ui.Dark;
        btnCancel.Location = new Point(bottomPanel.Width - 280, 13);
        btnCancel.Height = 36;
        btnCancel.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        btnCancel.Click += (s, e) => Close();
        bottomPanel.Controls.Add(btnCancel);

        Controls.Add(bottomPanel);
        bottomPanel.BringToFront();
    }

    private void SaveProfile()
    {
        string name = _txtName.Text.Trim();
        string email = _txtEmail.Text.Trim();
        string newPass = _txtNewPassword.Text;
        string confirmPass = _txtConfirmPassword.Text;

        if (string.IsNullOrWhiteSpace(name))
        {
            MessageBox.Show("Lütfen ad ve soyadınızı giriniz.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            _txtName.Focus();
            return;
        }

        if (string.IsNullOrWhiteSpace(email) || !email.Contains('@'))
        {
            MessageBox.Show("Lütfen geçerli bir e-posta adresi giriniz.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            _txtEmail.Focus();
            return;
        }

        if (!string.IsNullOrEmpty(newPass))
        {
            if (newPass.Length < 4)
            {
                MessageBox.Show("Yeni şifreniz en az 4 karakter olmalıdır.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                _txtNewPassword.Focus();
                return;
            }

            if (newPass != confirmPass)
            {
                MessageBox.Show("Girdiğiniz yeni şifreler birbiriyle uyuşmuyor.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                _txtConfirmPassword.Focus();
                return;
            }
        }

        try
        {
            _authController.UpdateProfile(_user.Id, name, email, string.IsNullOrEmpty(newPass) ? null : newPass);
            
            _user.FullName = name;
            _user.Email = email;
            if (!string.IsNullOrEmpty(newPass))
            {
                _user.PasswordHash = newPass;
            }

            ProfileUpdated = true;
            MessageBox.Show("Profil bilgileriniz başarıyla güncellendi!", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
            Close();
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}
