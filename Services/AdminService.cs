using MySqlConnector;
using SahneO.Data;
using SahneO.Models;

namespace SahneO.Services;

public class AdminService
{
    public List<User> GetUsers()
    {
        var list = new List<User>();
        using var con = Database.GetConnection();
        con.Open();
        using var cmd = new MySqlCommand("SELECT id, full_name, email, role, created_at FROM users ORDER BY id DESC", con);
        using var r = cmd.ExecuteReader();
        while (r.Read())
        {
            list.Add(new User
            {
                Id = r.GetInt32("id"),
                FullName = r.GetString("full_name"),
                Email = r.GetString("email"),
                Role = r.GetString("role"),
                CreatedAt = r.IsDBNull(r.GetOrdinal("created_at")) ? DateTime.MinValue : r.GetDateTime("created_at")
            });
        }
        return list;
    }

    public void DeleteUser(int id)
    {
        using var con = Database.GetConnection();
        con.Open();
        using var cmd = new MySqlCommand("DELETE FROM users WHERE id=@id", con);
        cmd.Parameters.AddWithValue("@id", id);
        cmd.ExecuteNonQuery();
    }

    public void UpdateUserRole(int id, string role)
    {
        using var con = Database.GetConnection();
        con.Open();
        using var cmd = new MySqlCommand("UPDATE users SET role=@role WHERE id=@id", con);
        cmd.Parameters.AddWithValue("@role", role);
        cmd.Parameters.AddWithValue("@id", id);
        cmd.ExecuteNonQuery();
    }

    public void UpdateUser(User user)
    {
        using var con = Database.GetConnection();
        con.Open();

        using var cmd = new MySqlCommand(
            "UPDATE users SET full_name=@name, email=@email, role=@role WHERE id=@id", con);

        cmd.Parameters.AddWithValue("@name", user.FullName.Trim());
        cmd.Parameters.AddWithValue("@email", user.Email.Trim());
        cmd.Parameters.AddWithValue("@role", user.Role);
        cmd.Parameters.AddWithValue("@id", user.Id);

        cmd.ExecuteNonQuery();
    }


    public List<Play> GetAllPlays()
    {
        var list = new List<Play>();
        using var con = Database.GetConnection();
        con.Open();
        using var cmd = new MySqlCommand("SELECT id, title, description, genre, duration_minutes, age_limit, COALESCE(poster_image,'') as poster_image FROM plays ORDER BY id DESC", con);
        using var r = cmd.ExecuteReader();
        while (r.Read())
        {
            list.Add(new Play
            {
                Id = r.GetInt32("id"),
                Title = r.GetString("title"),
                Description = r.GetString("description"),
                Genre = r.GetString("genre"),
                DurationMinutes = r.GetInt32("duration_minutes"),
                AgeLimit = r.GetString("age_limit"),
                PosterImage = r.GetString("poster_image")
            });
        }
        return list;
    }

    public void AddPlay(Play play)
    {
        using var con = Database.GetConnection();
        con.Open();
        using var cmd = new MySqlCommand(
            "INSERT INTO plays (title, description, genre, duration_minutes, age_limit, poster_image, is_active) VALUES (@title, @description, @genre, @duration, @age, @poster, 1)", con);
        cmd.Parameters.AddWithValue("@title", play.Title.Trim());
        cmd.Parameters.AddWithValue("@description", play.Description.Trim());
        cmd.Parameters.AddWithValue("@genre", play.Genre.Trim());
        cmd.Parameters.AddWithValue("@duration", play.DurationMinutes);
        cmd.Parameters.AddWithValue("@age", play.AgeLimit.Trim());
        cmd.Parameters.AddWithValue("@poster", play.PosterImage ?? "");
        cmd.ExecuteNonQuery();
    }

    public void DeletePlay(int id)
    {
        using var con = Database.GetConnection();
        con.Open();
        using var cmd = new MySqlCommand("DELETE FROM plays WHERE id=@id", con);
        cmd.Parameters.AddWithValue("@id", id);
        cmd.ExecuteNonQuery();
    }
        public void UpdatePlay(Play play)
    {
        using var con = Database.GetConnection();
        con.Open();

        using var cmd = new MySqlCommand(
            "UPDATE plays SET title=@title, description=@description, genre=@genre, duration_minutes=@duration, age_limit=@age, poster_image=@poster WHERE id=@id", con);

        cmd.Parameters.AddWithValue("@title", play.Title.Trim());
        cmd.Parameters.AddWithValue("@description", play.Description.Trim());
        cmd.Parameters.AddWithValue("@genre", play.Genre.Trim());
        cmd.Parameters.AddWithValue("@duration", play.DurationMinutes);
        cmd.Parameters.AddWithValue("@age", play.AgeLimit.Trim());
        cmd.Parameters.AddWithValue("@poster", play.PosterImage ?? "");
        cmd.Parameters.AddWithValue("@id", play.Id);

        cmd.ExecuteNonQuery();
    }

    public List<KeyValuePair<int, string>> GetAllHalls()
    {
        var list = new List<KeyValuePair<int, string>>();

        using var con = Database.GetConnection();
        con.Open();

        using var cmd = new MySqlCommand(
            "SELECT id, name FROM halls ORDER BY id ASC", con);

        using var r = cmd.ExecuteReader();

        while (r.Read())
        {
            list.Add(new KeyValuePair<int, string>(
                r.GetInt32("id"),
                r.GetString("name")
            ));
        }

        return list;
    }

    public List<Session> GetAllSessions()
    {
        var list = new List<Session>();

        using var con = Database.GetConnection();
        con.Open();

        string sql = @"
        SELECT 
            s.id,
            s.play_id,
            s.hall_id,
            p.title AS play_title,
            h.name AS hall_name,
            s.starts_at,
            s.ticket_price
        FROM sessions s
        INNER JOIN plays p ON s.play_id = p.id
        INNER JOIN halls h ON s.hall_id = h.id
        ORDER BY s.starts_at ASC";

        using var cmd = new MySqlCommand(sql, con);
        using var r = cmd.ExecuteReader();

        while (r.Read())
        {
            list.Add(new Session
            {
                Id = r.GetInt32("id"),
                PlayId = r.GetInt32("play_id"),
                HallId = r.GetInt32("hall_id"),
                PlayTitle = r.GetString("play_title"),
                HallName = r.GetString("hall_name"),
                StartsAt = r.GetDateTime("starts_at"),
                TicketPrice = r.GetDecimal("ticket_price")
            });
        }

        return list;
    }

    public void AddSession(Session session)
    {
        using var con = Database.GetConnection();
        con.Open();

        string sql = @"
        INSERT INTO sessions 
        (play_id, hall_id, starts_at, ticket_price)
        VALUES 
        (@playId, @hallId, @startsAt, @ticketPrice)";

        using var cmd = new MySqlCommand(sql, con);

        cmd.Parameters.AddWithValue("@playId", session.PlayId);
        cmd.Parameters.AddWithValue("@hallId", session.HallId);
        cmd.Parameters.AddWithValue("@startsAt", session.StartsAt);
        cmd.Parameters.AddWithValue("@ticketPrice", session.TicketPrice);

        cmd.ExecuteNonQuery();
    }


    public void UpdateSession(Session session)
    {
        using var con = Database.GetConnection();
        con.Open();

        string sql = @"
        UPDATE sessions
        SET play_id=@playId,
            hall_id=@hallId,
            starts_at=@startsAt,
            ticket_price=@ticketPrice
        WHERE id=@id";

        using var cmd = new MySqlCommand(sql, con);

        cmd.Parameters.AddWithValue("@playId", session.PlayId);
        cmd.Parameters.AddWithValue("@hallId", session.HallId);
        cmd.Parameters.AddWithValue("@startsAt", session.StartsAt);
        cmd.Parameters.AddWithValue("@ticketPrice", session.TicketPrice);
        cmd.Parameters.AddWithValue("@id", session.Id);

        cmd.ExecuteNonQuery();
    }


    public void DeleteSession(int id)
    {
        using var con = Database.GetConnection();
        con.Open();

        using var cmd = new MySqlCommand(
            "DELETE FROM sessions WHERE id=@id", con);

        cmd.Parameters.AddWithValue("@id", id);
        cmd.ExecuteNonQuery();
    }


    public (int TotalUsers, int TotalPlays, int SoldTickets, int UpcomingSessions) GetDashboardStats()
    {
        using var con = Database.GetConnection();
        con.Open();

        int GetCount(string sql)
        {
            using var cmd = new MySqlCommand(sql, con);
            return Convert.ToInt32(cmd.ExecuteScalar());
        }

        int totalUsers = GetCount(
            "SELECT COUNT(*) FROM users");

        int totalPlays = GetCount(
            "SELECT COUNT(*) FROM plays");

        int soldTickets = GetCount(
            "SELECT COUNT(*) FROM reservations WHERE status = 'Aktif'");

        int upcomingSessions = GetCount(
            "SELECT COUNT(*) FROM sessions WHERE starts_at > NOW()");

        return (totalUsers, totalPlays, soldTickets, upcomingSessions);
    }

}
