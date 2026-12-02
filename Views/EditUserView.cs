
using SahneO.Models;

namespace SahneO.Views;

public class EditUserView : Form
{
    private readonly User _user;

    private TextBox txtFullName = null!;
    private TextBox txtEmail = null!;
    private ComboBox cmbRole = null!;

    public User? UpdatedUser { get; private set; }

    public EditUserView(User user)
    {
        _user = user;

        Text = "Kullanıcı Düzenle";
        Size = new Size(450, 350);
        StartPosition = FormStartPosition.CenterParent;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;

        var lblName = new Label
        {
            Text = "Ad Soyad:",
            Location = new Point(30, 30),
            AutoSize = true
        };

        txtFullName = new TextBox
        {
            Location = new Point(140, 27),
            Width = 240,
            Text = user.FullName
        };

        var lblEmail = new Label
        {
            Text = "E-posta:",
            Location = new Point(30, 85),
            AutoSize = true
        };

        txtEmail = new TextBox
        {
            Location = new Point(140, 82),
            Width = 240,
            Text = user.Email
        };

        var lblRole = new Label
        {
            Text = "Rol:",
            Location = new Point(30, 140),
            AutoSize = true
        };

        cmbRole = new ComboBox
        {
            Location = new Point(140, 137),
            Width = 240,
            DropDownStyle = ComboBoxStyle.DropDownList
        };

        cmbRole.Items.Add("customer");
        cmbRole.Items.Add("admin");
        cmbRole.SelectedItem = user.Role;

        var btnSave = new Button
        {
            Text = "Kaydet",
            Location = new Point(140, 210),
            Width = 110,
            Height = 35
        };

        btnSave.Click += (s, e) =>
        {
            if (string.IsNullOrWhiteSpace(txtFullName.Text) ||
                string.IsNullOrWhiteSpace(txtEmail.Text) ||
                cmbRole.SelectedItem == null)
            {
                MessageBox.Show("Lütfen bütün alanları doldurun.");
                return;
            }

            if (!txtEmail.Text.Contains("@"))
            {
                MessageBox.Show("Geçerli bir e-posta girin.");
                return;
            }

            UpdatedUser = new User
            {
                Id = _user.Id,
                FullName = txtFullName.Text.Trim(),
                Email = txtEmail.Text.Trim(),
                Role = cmbRole.SelectedItem.ToString()!,
                PasswordHash = _user.PasswordHash,
                CreatedAt = _user.CreatedAt
            };

            DialogResult = DialogResult.OK;
            Close();
        };

        var btnCancel = new Button
        {
            Text = "İptal",
            Location = new Point(270, 210),
            Width = 110,
            Height = 35
        };

        btnCancel.Click += (s, e) =>
        {
            DialogResult = DialogResult.Cancel;
            Close();
        };

        Controls.AddRange(new Control[]
        {
            lblName, txtFullName,
            lblEmail, txtEmail,
            lblRole, cmbRole,
            btnSave, btnCancel
        });
    }
}
