using MySqlConnector;
using System.Text.Json;

namespace SahneO.Data;

public static class Database
{
    private sealed class Settings { public Dictionary<string, string>? ConnectionStrings { get; set; } }
    private static readonly string ConnectionString = LoadConnectionString();

    private static string LoadConnectionString()
    {
        var path = Path.Combine(AppContext.BaseDirectory, "appsettings.json");
        if (!File.Exists(path)) throw new FileNotFoundException("appsettings.json bulunamadı.");
        var settings = JsonSerializer.Deserialize<Settings>(File.ReadAllText(path));
        return settings?.ConnectionStrings?["Default"] ?? throw new InvalidOperationException("Default bağlantı ayarı bulunamadı.");
    }

    public static MySqlConnection GetConnection() => new(ConnectionString);

    public static void Initialize()
    {
        using var connection = GetConnection();
        connection.Open();
        using var command = new MySqlCommand("SELECT 1", connection);
        command.ExecuteScalar();

        
        try
        {
            using var alterCmd = new MySqlCommand(
                "ALTER TABLE plays ADD COLUMN IF NOT EXISTS poster_image VARCHAR(500) NULL DEFAULT '';", connection);
            alterCmd.ExecuteNonQuery();
        }
        catch
        {
            
            try
            {
                using var checkCmd = new MySqlCommand(
                    "SELECT COUNT(*) FROM information_schema.COLUMNS WHERE TABLE_SCHEMA = DATABASE() AND TABLE_NAME = 'plays' AND COLUMN_NAME = 'poster_image';", connection);
                int count = Convert.ToInt32(checkCmd.ExecuteScalar());
                if (count == 0)
                {
                    using var addCmd = new MySqlCommand("ALTER TABLE plays ADD COLUMN poster_image VARCHAR(500) NULL DEFAULT '';", connection);
                    addCmd.ExecuteNonQuery();
                }
            }
            catch { }
        }

        using var commentTableCmd = new MySqlCommand(@"
            CREATE TABLE IF NOT EXISTS play_comments (
                id INT AUTO_INCREMENT PRIMARY KEY,
                play_id INT NOT NULL,
                user_id INT NOT NULL,
                comment_text TEXT NOT NULL,
                created_at DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP
            );", connection);
        commentTableCmd.ExecuteNonQuery();
    }
}

