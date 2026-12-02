using System.IO;
using System.Net;
using System.Net.Mail;
using System.Text;
using System.Text.Json;
using System.Windows.Forms;

namespace SahneO.Services;

public class EmailService
{
    private sealed class AppEmailSettings
    {
        public EmailConfig? Email { get; set; }
    }

    private sealed class EmailConfig
    {
        public string? SmtpHost { get; set; }
        public int? SmtpPort { get; set; }
        public bool? EnableSsl { get; set; }
        public string? SenderEmail { get; set; }
        public string? SenderPassword { get; set; }
        public string? SenderName { get; set; }
    }

    private static readonly EmailConfig Config = LoadEmailConfig();

    private static string SmtpHost =>
        !string.IsNullOrWhiteSpace(Config.SmtpHost)
            ? Config.SmtpHost.Trim()
            : (Environment.GetEnvironmentVariable("SAHNEO_SMTP_HOST") ?? "smtp.gmail.com");

    private static int SmtpPort =>
        Config.SmtpPort is > 0
            ? Config.SmtpPort.Value
            : (int.TryParse(Environment.GetEnvironmentVariable("SAHNEO_SMTP_PORT"), out var p) ? p : 587);

    private static bool EnableSsl => Config.EnableSsl ?? true;

    private static string SenderEmail =>
        !string.IsNullOrWhiteSpace(Config.SenderEmail)
            ? Config.SenderEmail.Trim()
            : (Environment.GetEnvironmentVariable("SAHNEO_SMTP_USER") ?? "");

    private static string SenderPassword =>
        !string.IsNullOrWhiteSpace(Config.SenderPassword)
            ? Config.SenderPassword
            : (Environment.GetEnvironmentVariable("SAHNEO_SMTP_PASS") ?? "");

    private static string SenderName =>
        !string.IsNullOrWhiteSpace(Config.SenderName)
            ? Config.SenderName.Trim()
            : "SahneO Gişe & Rezervasyon";

    public static bool IsConfigured =>
        !string.IsNullOrWhiteSpace(SenderEmail) &&
        !string.IsNullOrWhiteSpace(SenderPassword);

    private static EmailConfig LoadEmailConfig()
    {
        try
        {
            var path = Path.Combine(AppContext.BaseDirectory, "appsettings.json");
            if (!File.Exists(path)) return new EmailConfig();

            var json = File.ReadAllText(path);
            var parsed = JsonSerializer.Deserialize<AppEmailSettings>(json, new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            });

            return parsed?.Email ?? new EmailConfig();
        }
        catch
        {
            return new EmailConfig();
        }
    }

    public void SendReservationCreated(
        string toEmail,
        string recipientName,
        int reservationId,
        string playTitle,
        string hallName,
        DateTime startsAt,
        string seatCode,
        decimal price)
    {
        if (string.IsNullOrWhiteSpace(toEmail)) return;

        string subject = $"SahneO | Rezervasyonunuz Onaylandı (#{reservationId})";
        string body = $"""
            Merhaba {(string.IsNullOrWhiteSpace(recipientName) ? "Değerli Misafirimiz" : recipientName)},

            Rezervasyonunuz başarıyla oluşturulmuştur. Bilet ve seans detaylarınız aşağıdadır:

            • Rezervasyon No : #{reservationId}
            • Oyun           : {playTitle}
            • Salon          : {hallName}
            • Tarih & Saat   : {startsAt:dd.MM.yyyy HH:mm}
            • Koltuk         : {seatCode}
            • Ücret          : {price:N2} TL
            • Durum          : Aktif

            İyi seyirler dileriz!
            {SenderName}
            """;

        TrySend(toEmail, subject, body);
    }

    public void SendReservationCancelled(
        string toEmail,
        string recipientName,
        int reservationId,
        string playTitle,
        string hallName,
        DateTime startsAt,
        string seatCode,
        decimal price)
    {
        if (string.IsNullOrWhiteSpace(toEmail)) return;

        string subject = $"SahneO | Rezervasyonunuz İptal Edildi (#{reservationId})";
        string body = $"""
            Merhaba {(string.IsNullOrWhiteSpace(recipientName) ? "Değerli Misafirimiz" : recipientName)},

            Aşağıdaki rezervasyonunuz iptal edilmiştir:

            • Rezervasyon No : #{reservationId}
            • Oyun           : {playTitle}
            • Salon          : {hallName}
            • Tarih & Saat   : {startsAt:dd.MM.yyyy HH:mm}
            • Koltuk         : {seatCode}
            • Ücret          : {price:N2} TL
            • Durum          : İptal

            Yeni bir seans için dilediğiniz zaman SahneO üzerinden rezervasyon oluşturabilirsiniz.

            {SenderName}
            """;

        TrySend(toEmail, subject, body);
    }

    public void SendPasswordResetCode(string toEmail, string recipientName, string resetCode)
    {
        if (string.IsNullOrWhiteSpace(toEmail)) return;

        string subject = "SahneO | Şifre Sıfırlama Doğrulama Kodunuz";
        string body = $"""
            Merhaba {(string.IsNullOrWhiteSpace(recipientName) ? "Değerli Kullanıcımız" : recipientName)},

            SahneO hesabınız için şifre sıfırlama talebinde bulundunuz.

            • Tek Kullanımlık Doğrulama Kodunuz : {resetCode}
            • Geçerlilik Süresi                  : 10 Dakika

            Güvenliğiniz için bu kodu kimseyle paylaşmayınız. Talebi siz oluşturmadıysanız bu e-postayı dikkate almayabilirsiniz.

            {SenderName}
            """;

        TrySend(toEmail, subject, body);
    }

    private static void TrySend(string toEmail, string subject, string body)
    {
        try
        {
            if (!IsConfigured)
            {
                MessageBox.Show(
                    "E-posta gönderilemedi: appsettings.json içindeki 'Email' ayarlarında SenderEmail ve SenderPassword tanımlı değil.",
                    "E-posta Ayarı Eksik",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            using var client = new SmtpClient(SmtpHost, SmtpPort)
            {
                EnableSsl = EnableSsl,
                DeliveryMethod = SmtpDeliveryMethod.Network,
                UseDefaultCredentials = false,
                Credentials = new NetworkCredential(SenderEmail, SenderPassword)
            };

            using var message = new MailMessage
            {
                From = new MailAddress(SenderEmail, SenderName, Encoding.UTF8),
                Subject = subject,
                Body = body,
                BodyEncoding = Encoding.UTF8,
                SubjectEncoding = Encoding.UTF8,
                IsBodyHtml = false
            };
            message.To.Add(toEmail.Trim());

            client.Send(message);
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                "E-posta gönderilirken hata oluştu:\n" + ex.Message,
                "E-posta Hatası",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }
    }
}