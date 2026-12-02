using System.Drawing;
using System.Drawing.Drawing2D;

namespace SahneO.Views;

internal static class Ui
{
    public static readonly Color Green=Color.FromArgb(112,151,91), Dark=Color.FromArgb(44,57,43), Pale=Color.FromArgb(239,245,234), White=Color.White, Muted=Color.FromArgb(105,115,101), Pistachio=Color.FromArgb(99,130,77);

    public static readonly Image? Logo = LoadLogo();
    public static readonly Icon? AppIcon = LoadAppIcon();

    private static Image? LoadLogo()
    {
        string[] candidates = {
            Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Resources", "logo.png"),
            Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "Resources", "logo.png"),
            Path.Combine(Directory.GetCurrentDirectory(), "Resources", "logo.png")
        };
        foreach (var path in candidates)
        {
            if (File.Exists(path))
            {
                try { return Image.FromFile(path); } catch { }
            }
        }
        return null;
    }

    private static Icon? LoadAppIcon()
    {
        string[] candidates = {
            Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Resources", "logo.ico"),
            Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "Resources", "logo.ico"),
            Path.Combine(Directory.GetCurrentDirectory(), "Resources", "logo.ico")
        };
        foreach (var path in candidates)
        {
            if (File.Exists(path))
            {
                try { return new Icon(path); } catch { }
            }
        }
        return null;
    }

    public static void Style(Form f)
    {
        f.BackColor = Pale;
        f.Font = new Font("Segoe UI", 10);
        f.StartPosition = FormStartPosition.CenterScreen;
        f.MinimumSize = new Size(850, 600);
        if (AppIcon != null) f.Icon = AppIcon;
    }

    public static Label Label(string text,int size=10,bool bold=false){return new Label{Text=text,AutoSize=true,Font=new Font("Segoe UI",size,bold?FontStyle.Bold:FontStyle.Regular),ForeColor=Dark,Margin=new Padding(4,8,4,8)};}
    public static TextBox TextBox(bool password=false){return new TextBox{Font=new Font("Segoe UI",11),Width=300,UseSystemPasswordChar=password,Margin=new Padding(4,5,4,12)};}
    public static Button Button(string text){return new Button{Text=text,AutoSize=true,BackColor=Green,ForeColor=White,FlatStyle=FlatStyle.Flat,Font=new Font("Segoe UI",10,FontStyle.Bold),Padding=new Padding(14,8,14,8),Margin=new Padding(5),Cursor=Cursors.Hand};}

    public static Panel Header(string title,string subtitle)
    {
        var p = new Panel { Dock = DockStyle.Top, Height = 100, BackColor = White, Padding = new Padding(18, 10, 20, 10) };

        int textLeft = 28;
        if (Logo != null)
        {
            var logoBox = new PictureBox
            {
                Image = Logo,
                SizeMode = PictureBoxSizeMode.Zoom,
                Size = new Size(118, 80),
                Location = new Point(18, 10),
                BackColor = Color.Transparent
            };
            p.Controls.Add(logoBox);
            textLeft = 148;
        }

        var t = Label(title, 15, true);
        t.ForeColor = Pistachio;
        t.Location = new Point(textLeft, 22);
        p.Controls.Add(t);

        var s = Label(subtitle, 9);
        s.ForeColor = Muted;
        s.Location = new Point(textLeft + 1, t.Bottom + 2);
        p.Controls.Add(s);

        t.SizeChanged += (sender, e) =>
        {
            s.Location = new Point(textLeft + 1, t.Bottom + 2);
            p.Height = Math.Max(100, s.Bottom + 12);
        };

        p.Height = Math.Max(100, s.Bottom + 12);
        return p;
    }

    public static GraphicsPath CreateRoundedRectangle(Rectangle rect, int radius)
    {
        var path = new GraphicsPath();
        int d = radius * 2;
        path.AddArc(rect.X, rect.Y, d, d, 180, 90);
        path.AddArc(rect.Right - d, rect.Y, d, d, 270, 90);
        path.AddArc(rect.Right - d, rect.Bottom - d, d, d, 0, 90);
        path.AddArc(rect.X, rect.Bottom - d, d, d, 90, 90);
        path.CloseFigure();
        return path;
    }
}
