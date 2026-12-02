namespace SahneO.Views;

public partial class LoginView
{
    private System.ComponentModel.IContainer? components = null;
    private Panel card = null!;
    private PictureBox cardLogo = null!;
    private Label titleLabel = null!;
    private Label emailLabel = null!;
    private TextBox emailTextBox = null!;
    private Label passwordLabel = null!;
    private TextBox passwordTextBox = null!;
    private CheckBox rememberCheckBox = null!;
    private LinkLabel forgotPasswordLink = null!;
    private Button loginButton = null!;
    private Button registerButton = null!;

    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
            components.Dispose();
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        card = new Panel();
        cardLogo = new PictureBox();
        titleLabel = new Label();
        emailLabel = new Label();
        emailTextBox = new TextBox();
        passwordLabel = new Label();
        passwordTextBox = new TextBox();
        rememberCheckBox = new CheckBox();
        forgotPasswordLink = new LinkLabel();
        loginButton = new Button();
        registerButton = new Button();
        card.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)cardLogo).BeginInit();
        SuspendLayout();
        

        card.BackColor = Color.White;
        card.Location = new Point(255, 95);
        card.Name = "card";
        card.Padding = new Padding(35);
        card.Size = new Size(440, 460);
        card.TabIndex = 0;
        
        
       
        cardLogo.BackColor = Color.Transparent;
        cardLogo.Location = new Point(160, 15);
        cardLogo.Name = "cardLogo";
        cardLogo.Size = new Size(120, 66);
        cardLogo.SizeMode = PictureBoxSizeMode.Zoom;
        cardLogo.TabIndex = 0;
        cardLogo.TabStop = false;
       

        titleLabel.AutoSize = true;
        titleLabel.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
        titleLabel.ForeColor = Color.FromArgb(99, 130, 77);
        titleLabel.Location = new Point(40, 86);
        titleLabel.Name = "titleLabel";
        titleLabel.Size = new Size(145, 32);
        titleLabel.TabIndex = 1;
        titleLabel.Text = "Hoş geldin!";
        

        emailLabel.AutoSize = true;
        emailLabel.Font = new Font("Segoe UI", 10F);
        emailLabel.ForeColor = Color.FromArgb(105, 115, 101);
        emailLabel.Location = new Point(40, 126);
        emailLabel.Name = "emailLabel";
        emailLabel.Size = new Size(48, 19);
        emailLabel.TabIndex = 2;
        emailLabel.Text = "E-posta";
        

        emailTextBox.Font = new Font("Segoe UI", 11F);
        emailTextBox.Location = new Point(40, 150);
        emailTextBox.Name = "emailTextBox";
        emailTextBox.Size = new Size(360, 27);
        emailTextBox.TabIndex = 3;
      

        passwordLabel.AutoSize = true;
        passwordLabel.Font = new Font("Segoe UI", 10F);
        passwordLabel.ForeColor = Color.FromArgb(105, 115, 101);
        passwordLabel.Location = new Point(40, 190);
        passwordLabel.Name = "passwordLabel";
        passwordLabel.Size = new Size(36, 19);
        passwordLabel.TabIndex = 4;
        passwordLabel.Text = "Şifre";
        

        
        passwordTextBox.Font = new Font("Segoe UI", 11F);
        passwordTextBox.Location = new Point(40, 214);
        passwordTextBox.Name = "passwordTextBox";
        passwordTextBox.Size = new Size(360, 27);
        passwordTextBox.TabIndex = 5;
        passwordTextBox.UseSystemPasswordChar = true;
        

        rememberCheckBox.AutoSize = true;
        rememberCheckBox.Cursor = Cursors.Hand;
        rememberCheckBox.Font = new Font("Segoe UI", 9F);
        rememberCheckBox.ForeColor = Color.FromArgb(105, 115, 101);
        rememberCheckBox.Location = new Point(40, 254);
        rememberCheckBox.Name = "rememberCheckBox";
        rememberCheckBox.Size = new Size(91, 19);
        rememberCheckBox.TabIndex = 6;
        rememberCheckBox.Text = "Beni hatırla";
        rememberCheckBox.UseVisualStyleBackColor = true;
        


        forgotPasswordLink.ActiveLinkColor = Color.FromArgb(44, 57, 43);
        forgotPasswordLink.AutoSize = true;
        forgotPasswordLink.Font = new Font("Segoe UI", 9F);
        forgotPasswordLink.LinkBehavior = LinkBehavior.HoverUnderline;
        forgotPasswordLink.LinkColor = Color.FromArgb(112, 151, 91);
        forgotPasswordLink.Location = new Point(298, 256);
        forgotPasswordLink.Name = "forgotPasswordLink";
        forgotPasswordLink.Size = new Size(102, 15);
        forgotPasswordLink.TabIndex = 7;
        forgotPasswordLink.TabStop = true;
        forgotPasswordLink.Text = "Şifremi unuttum";
        forgotPasswordLink.VisitedLinkColor = Color.FromArgb(112, 151, 91);

        
        loginButton.BackColor = Color.FromArgb(112, 151, 91);
        loginButton.Cursor = Cursors.Hand;
        loginButton.FlatStyle = FlatStyle.Flat;
        loginButton.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        loginButton.ForeColor = Color.White;
        loginButton.Location = new Point(40, 290);
        loginButton.Name = "loginButton";
        loginButton.Size = new Size(360, 42);
        loginButton.TabIndex = 8;
        loginButton.Text = "Giriş Yap";
        loginButton.UseVisualStyleBackColor = false;
        

        registerButton.BackColor = Color.FromArgb(239, 245, 234);
        registerButton.Cursor = Cursors.Hand;
        registerButton.FlatStyle = FlatStyle.Flat;
        registerButton.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        registerButton.ForeColor = Color.FromArgb(44, 57, 43);
        registerButton.Location = new Point(40, 342);
        registerButton.Name = "registerButton";
        registerButton.Size = new Size(360, 42);
        registerButton.TabIndex = 9;
        registerButton.Text = "Hesap oluştur";
        registerButton.UseVisualStyleBackColor = false;
        

        card.Controls.Add(cardLogo);
        card.Controls.Add(titleLabel);
        card.Controls.Add(emailLabel);
        card.Controls.Add(emailTextBox);
        card.Controls.Add(passwordLabel);
        card.Controls.Add(passwordTextBox);
        card.Controls.Add(rememberCheckBox);
        card.Controls.Add(forgotPasswordLink);
        card.Controls.Add(loginButton);
        card.Controls.Add(registerButton);
       


        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = Color.FromArgb(239, 245, 234);
        ClientSize = new Size(950, 650);
        Controls.Add(card);
        Font = new Font("Segoe UI", 10F);
        MinimumSize = new Size(850, 600);
        Name = "LoginView";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "SahneO | Giriş";
        card.ResumeLayout(false);
        card.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)cardLogo).EndInit();
        ResumeLayout(false);
    }
}
