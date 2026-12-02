using MySqlConnector;
using SahneO.Data;
using SahneO.Models;

namespace SahneO.Services;

public class AuthService
{
    public User? Login(string email, string password)
    {
        using var con = Database.GetConnection(); con.Open();
        using var cmd = new MySqlCommand("SELECT id, full_name, email, password_hash, role FROM users WHERE email=@email LIMIT 1", con);
        cmd.Parameters.AddWithValue("@email", email.Trim());
        using var r = cmd.ExecuteReader();
        if (!r.Read()) return null;

        var stored = r.GetString("password_hash");
        if (stored != password) return null;

        return new User { Id = r.GetInt32("id"), FullName = r.GetString("full_name"), Email = r.GetString("email"), PasswordHash = stored, Role = r.GetString("role") };
    }

    public void Register(string name, string email, string password)
    {
        using var con = Database.GetConnection(); con.Open();
        using var cmd = new MySqlCommand("INSERT INTO users(full_name,email,password_hash,role) VALUES(@name,@email,@password,'customer')", con);
        cmd.Parameters.AddWithValue("@name", name.Trim());
        cmd.Parameters.AddWithValue("@email", email.Trim());
        cmd.Parameters.AddWithValue("@password", password);
        cmd.ExecuteNonQuery();
    }

    public void UpdateProfile(int userId, string fullName, string email, string? newPassword)
    {
        using var con = Database.GetConnection(); con.Open();

        // E-posta benzersizliği kontrolü (kendi e-postası hariç)
        using var checkCmd = new MySqlCommand("SELECT COUNT(*) FROM users WHERE email=@email AND id!=@id", con);
        checkCmd.Parameters.AddWithValue("@email", email.Trim());
        checkCmd.Parameters.AddWithValue("@id", userId);
        int exists = Convert.ToInt32(checkCmd.ExecuteScalar());
        if (exists > 0) throw new InvalidOperationException("Bu e-posta adresi başka bir kullanıcı tarafından kullanılmaktadır.");

        string query = string.IsNullOrWhiteSpace(newPassword)
            ? "UPDATE users SET full_name=@name, email=@email WHERE id=@id"
            : "UPDATE users SET full_name=@name, email=@email, password_hash=@pass WHERE id=@id";

        using var cmd = new MySqlCommand(query, con);
        cmd.Parameters.AddWithValue("@name", fullName.Trim());
        cmd.Parameters.AddWithValue("@email", email.Trim());
        cmd.Parameters.AddWithValue("@id", userId);
        if (!string.IsNullOrWhiteSpace(newPassword))
        {
            cmd.Parameters.AddWithValue("@pass", newPassword);
        }
        cmd.ExecuteNonQuery();
    }

    public (User? User, string? ErrorMessage) LoginWithDetails(string email, string password)
    {
        var cleanEmail = email.Trim();
        if (string.IsNullOrWhiteSpace(cleanEmail) && string.IsNullOrWhiteSpace(password))
            return (null, "Lütfen e-posta ve şifre giriniz.");

        if (string.IsNullOrWhiteSpace(cleanEmail))
            return (null, "Lütfen e-posta adresinizi giriniz.");

        if (string.IsNullOrWhiteSpace(password))
            return (null, "Lütfen şifrenizi giriniz.");

        using var con = Database.GetConnection();
        con.Open();
        using var cmd = new MySqlCommand(
            "SELECT id, full_name, email, password_hash, role FROM users WHERE email=@email LIMIT 1", con);
        cmd.Parameters.AddWithValue("@email", cleanEmail);

        using var r = cmd.ExecuteReader();
        if (!r.Read())
            return (null, "E-posta adresi hatalı veya kayıtlı değil.");

        var stored = r.GetString("password_hash");
        if (stored != password)
            return (null, "Şifre hatalı.");

        var user = new User
        {
            Id = r.GetInt32("id"),
            FullName = r.GetString("full_name"),
            Email = r.GetString("email"),
            PasswordHash = stored,
            Role = r.GetString("role")
        };

        return (user, null);
    }
    public (bool Exists, string FullName) GetUserByEmail(string email)
    {
        using var con = Database.GetConnection();
        con.Open();
        using var cmd = new MySqlCommand("SELECT full_name FROM users WHERE email=@email LIMIT 1", con);
        cmd.Parameters.AddWithValue("@email", email.Trim());
        var result = cmd.ExecuteScalar();
        if (result == null) return (false, "");
        return (true, result.ToString() ?? "");
    }

    public void ResetPasswordByEmail(string email, string newPassword)
    {
        using var con = Database.GetConnection();
        con.Open();
        using var cmd = new MySqlCommand("UPDATE users SET password_hash=@pass WHERE email=@email", con);
        cmd.Parameters.AddWithValue("@pass", newPassword);
        cmd.Parameters.AddWithValue("@email", email.Trim());
        int affected = cmd.ExecuteNonQuery();
        if (affected == 0)
            throw new InvalidOperationException("Kullanıcı bulunamadı veya şifre güncellenemedi.");
    }
}