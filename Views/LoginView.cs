using SahneO.Controllers;
using SahneO.Services;

namespace SahneO.Views;

public partial class LoginView : Form
   
{
    private readonly AuthController _controller;
    private static readonly string RememberPath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "SahneO", "remembered_email.txt");

    public LoginView(AuthController controller)
    {
        _controller = controller;
        Ui.Style(this);
        BackColor = Color.FromArgb(145, 180, 128);
        Text = "SahneO | Giriş";
        ClientSize = new Size(950, 650);

        var card = new Panel
        {
            BackColor = Color.White,
            Size = new Size(440, 480),
            Padding = new Padding(35)
        };
        void CenterCard()
        {
            card.Location = new Point((ClientSize.Width - card.Width) / 2, (ClientSize.Height - card.Height) / 2);
        }
        CenterCard();
        Resize += (s, e) => CenterCard();
        Controls.Add(card);

        if (Ui.Logo != null)
        {
            var cardLogo = new PictureBox
            {
                Image = Ui.Logo,
                SizeMode = PictureBoxSizeMode.Zoom,
                Size = new Size(120, 66),
                Location = new Point((card.Width - 120) / 2, 15),
                BackColor = Color.Transparent
            };
            card.Controls.Add(cardLogo);
        }

        var title = Ui.Label("Hoş geldin!", 18, true);
        title.ForeColor = ColorTranslator.FromHtml("#63824D");
        title.Location = new Point(40, Ui.Logo != null ? 86 : 25);
        card.Controls.Add(title);

        var emailLabel = Ui.Label("E-posta");
        emailLabel.ForeColor = Ui.Muted;
        emailLabel.Location = new Point(40, Ui.Logo != null ? 126 : 65);
        card.Controls.Add(emailLabel);

        var email = Ui.TextBox();
        email.Location = new Point(40, Ui.Logo != null ? 150 : 89);
        email.Width = 360;
        card.Controls.Add(email);

        var passLabel = Ui.Label("Şifre");
        passLabel.ForeColor = Ui.Muted;
        passLabel.Location = new Point(40, Ui.Logo != null ? 190 : 129);
        card.Controls.Add(passLabel);

        var pass = Ui.TextBox(true);
        pass.Location = new Point(40, Ui.Logo != null ? 214 : 153);
        pass.Width = 360;
        card.Controls.Add(pass);

        var rememberMe = new CheckBox
        {
            Text = "Beni hatırla",
            Font = new Font("Segoe UI", 9f),
            ForeColor = Ui.Muted,
            Location = new Point(40, Ui.Logo != null ? 254 : 193),
            AutoSize = true,
            Cursor = Cursors.Hand
        };
        card.Controls.Add(rememberMe);

        var forgotPass = new LinkLabel
        {
            Text = "Şifremi unuttum",
            Font = new Font("Segoe UI", 9f),
            LinkColor = Ui.Green,
            ActiveLinkColor = Ui.Dark,
            VisitedLinkColor = Ui.Green,
            LinkBehavior = LinkBehavior.HoverUnderline,
            AutoSize = true,
            Location = new Point(298, Ui.Logo != null ? 256 : 195),
            Cursor = Cursors.Hand
        };
        card.Controls.Add(forgotPass);

        var login = Ui.Button("Giriş Yap");
        login.Location = new Point(40, Ui.Logo != null ? 290 : 229);
        login.Width = 360;
        login.Height = 42;
        card.Controls.Add(login);

        var register = Ui.Button("Hesap oluştur");
        register.BackColor = Ui.Pale;
        register.ForeColor = Ui.Dark;
        register.Location = new Point(40, Ui.Logo != null ? 342 : 281);
        register.Width = 360;
        register.Height = 42;
        card.Controls.Add(register);

        var statusLabel = new Label
        {
            Font = new Font("Segoe UI", 9.5f, FontStyle.Bold),
            Location = new Point(40, Ui.Logo != null ? 392 : 331),
            Size = new Size(360, 46),
            TextAlign = ContentAlignment.MiddleCenter
        };
        card.Controls.Add(statusLabel);

        try
        {
            if (File.Exists(RememberPath))
            {
                var savedEmail = File.ReadAllText(RememberPath).Trim();
                if (!string.IsNullOrEmpty(savedEmail))
                {
                    email.Text = savedEmail;
                    rememberMe.Checked = true;
                    ActiveControl = pass;
                }
            }
        }
        catch { }

        forgotPass.LinkClicked += (s, e) =>
        {
            using var forgotForm = new ForgotPasswordView(_controller);
            forgotForm.ShowDialog();
        };

        login.Click += async (s, e) =>
        {
            statusLabel.Text = "";
            try
            {
                var (user, errorMessage) = _controller.LoginWithDetails(email.Text, pass.Text);
                if (user == null)
                {
                    statusLabel.ForeColor = Color.Crimson;
                    statusLabel.Text = errorMessage ?? "E-posta veya şifre hatalı.";
                    return;
                }

                statusLabel.ForeColor = Color.SeaGreen;
                statusLabel.Text = "Giriş başarılı! Yönlendiriliyorsunuz...";
                login.Enabled = false;

                try
                {
                    if (rememberMe.Checked)
                    {
                        var dir = Path.GetDirectoryName(RememberPath);
                        if (!string.IsNullOrEmpty(dir) && !Directory.Exists(dir)) Directory.CreateDirectory(dir);
                        File.WriteAllText(RememberPath, email.Text.Trim());
                    }
                    else if (File.Exists(RememberPath))
                    {
                        File.Delete(RememberPath);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Beni Hatırla kaydı sırasında hata: " + ex.Message);
                }

                await Task.Delay(800);
                login.Enabled = true;
                statusLabel.Text = "";

                Hide();
                if (user.Role == "admin")
                {
                    using var adminPanel = new AdminView(user);
                    adminPanel.ShowDialog();
                }
                else
                {
                    using var home = new MainView(user);
                    home.ShowDialog();
                }
                Show();
            }
            catch (Exception ex)
            {
                login.Enabled = true;
                statusLabel.ForeColor = Color.Crimson;
                statusLabel.Text = ex.Message;
            }
        };

        register.Click += (s, e) =>
        {
            using var form = new RegisterView(_controller);
            form.ShowDialog();
        };
        AcceptButton = login;
    }
}