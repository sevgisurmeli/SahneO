using MySqlConnector;
using SahneO.Data;
using SahneO.Models;

namespace SahneO.Services;

public class TheatreService
{
    private readonly EmailService _emailService = new();

    public List<Play> GetPlays()
    {
        var list = new List<Play>(); using var con = Database.GetConnection(); con.Open();
        using var cmd = new MySqlCommand("SELECT id,title,description,genre,duration_minutes,age_limit, COALESCE(poster_image,'') AS poster_image FROM plays WHERE is_active=1 ORDER BY title", con);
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
    public List<TheatreHall> GetHalls()
    {
        var list = new List<TheatreHall>();

        using var con = Database.GetConnection();
        con.Open();

        using var cmd = new MySqlCommand(
            "SELECT id, name, row_count, seats_per_row FROM halls ORDER BY name",
            con);

        using var r = cmd.ExecuteReader();

        while (r.Read())
        {
            list.Add(new TheatreHall
            {
                Id = r.GetInt32("id"),
                Name = r.GetString("name"),
                Rows = r.GetInt32("row_count"),
                SeatsPerRow = r.GetInt32("seats_per_row")
            });
        }

        return list;
    }

    public void AddHall(string name, int rows, int seatsPerRow)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new InvalidOperationException("Salon adı boş bırakılamaz.");

        if (rows <= 0 || seatsPerRow <= 0)
            throw new InvalidOperationException("Sıra ve koltuk sayıları sıfırdan büyük olmalıdır.");

        using var con = Database.GetConnection();
        con.Open();

        using var cmd = new MySqlCommand(
            "INSERT INTO halls (name, row_count, seats_per_row) VALUES (@name, @rows, @seats)",
            con);

        cmd.Parameters.AddWithValue("@name", name.Trim());
        cmd.Parameters.AddWithValue("@rows", rows);
        cmd.Parameters.AddWithValue("@seats", seatsPerRow);

        cmd.ExecuteNonQuery();
    }

    public void UpdateHall(int id, string name, int rows, int seatsPerRow)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new InvalidOperationException("Salon adı boş bırakılamaz.");

        if (rows <= 0 || seatsPerRow <= 0)
            throw new InvalidOperationException("Sıra ve koltuk sayıları sıfırdan büyük olmalıdır.");

        using var con = Database.GetConnection();
        con.Open();

        using var cmd = new MySqlCommand(
            "UPDATE halls SET name=@name, row_count=@rows, seats_per_row=@seats WHERE id=@id",
            con);

        cmd.Parameters.AddWithValue("@id", id);
        cmd.Parameters.AddWithValue("@name", name.Trim());
        cmd.Parameters.AddWithValue("@rows", rows);
        cmd.Parameters.AddWithValue("@seats", seatsPerRow);

        if (cmd.ExecuteNonQuery() == 0)
            throw new InvalidOperationException("Salon bulunamadı.");
    }
    public void DeleteHall(int id)
    {
        using var con = Database.GetConnection();
        con.Open();

        using var checkCmd = new MySqlCommand(
            "SELECT COUNT(*) FROM sessions WHERE hall_id = @id",
            con);

        checkCmd.Parameters.AddWithValue("@id", id);

        if (Convert.ToInt32(checkCmd.ExecuteScalar()) > 0)
            throw new InvalidOperationException(
                "Bu salona bağlı seanslar bulunduğu için salon silinemez.");

        using var cmd = new MySqlCommand(
            "DELETE FROM halls WHERE id = @id",
            con);

        cmd.Parameters.AddWithValue("@id", id);

        if (cmd.ExecuteNonQuery() == 0)
            throw new InvalidOperationException("Salon bulunamadı.");
    }

    public List<PlayComment> GetPlayComments(int playId)
    {
        var list = new List<PlayComment>();
        using var con = Database.GetConnection();
        con.Open();

        using var cmd = new MySqlCommand(@"
            SELECT c.id, c.play_id, c.user_id, COALESCE(u.full_name, 'Kullanıcı') AS user_name, c.comment_text, c.created_at
            FROM play_comments c
            LEFT JOIN users u ON u.id = c.user_id
            WHERE c.play_id = @playId
            ORDER BY c.created_at DESC, c.id DESC", con);
        cmd.Parameters.AddWithValue("@playId", playId);

        using var r = cmd.ExecuteReader();
        while (r.Read())
        {
            list.Add(new PlayComment
            {
                Id = r.GetInt32("id"),
                PlayId = r.GetInt32("play_id"),
                UserId = r.GetInt32("user_id"),
                UserName = r.GetString("user_name"),
                CommentText = r.GetString("comment_text"),
                CreatedAt = r.GetDateTime("created_at")
            });
        }

        return list;
    }

    public void AddPlayComment(int playId, int userId, string commentText)
    {
        if (string.IsNullOrWhiteSpace(commentText))
            throw new InvalidOperationException("Lütfen boş olmayan bir yorum yazın.");

        using var con = Database.GetConnection();
        con.Open();

        using var cmd = new MySqlCommand(
            "INSERT INTO play_comments(play_id, user_id, comment_text) VALUES(@playId, @userId, @text)",
            con);
        cmd.Parameters.AddWithValue("@playId", playId);
        cmd.Parameters.AddWithValue("@userId", userId);
        cmd.Parameters.AddWithValue("@text", commentText.Trim());
        cmd.ExecuteNonQuery();
    }

    public void UpdatePlayComment(int commentId, int userId, string newText)
    {
        if (string.IsNullOrWhiteSpace(newText))
            throw new InvalidOperationException("Lütfen boş olmayan bir yorum yazın.");

        using var con = Database.GetConnection();
        con.Open();

        using var cmd = new MySqlCommand(
            "UPDATE play_comments SET comment_text = @text WHERE id = @id AND user_id = @userId",
            con);
        cmd.Parameters.AddWithValue("@id", commentId);
        cmd.Parameters.AddWithValue("@userId", userId);
        cmd.Parameters.AddWithValue("@text", newText.Trim());
        cmd.ExecuteNonQuery();
    }

    public void DeletePlayComment(int commentId, int userId)
    {
        using var con = Database.GetConnection();
        con.Open();

        using var cmd = new MySqlCommand(
            "DELETE FROM play_comments WHERE id = @id AND user_id = @userId",
            con);
        cmd.Parameters.AddWithValue("@id", commentId);
        cmd.Parameters.AddWithValue("@userId", userId);
        cmd.ExecuteNonQuery();
    }

    public List<Session> GetSessions(int playId)
    {
        var list = new List<Session>(); using var con = Database.GetConnection(); con.Open();
        using var cmd = new MySqlCommand("SELECT s.id,s.play_id,s.hall_id,p.title,h.name AS hall_name,s.starts_at,s.ticket_price FROM sessions s JOIN plays p ON p.id=s.play_id JOIN halls h ON h.id=s.hall_id WHERE s.play_id=@id AND s.starts_at>NOW() ORDER BY s.starts_at", con);
        cmd.Parameters.AddWithValue("@id", playId); using var r = cmd.ExecuteReader();
        while (r.Read()) list.Add(new Session { Id = r.GetInt32("id"), PlayId = r.GetInt32("play_id"), HallId = r.GetInt32("hall_id"), PlayTitle = r.GetString("title"), HallName = r.GetString("hall_name"), StartsAt = r.GetDateTime("starts_at"), TicketPrice = r.GetDecimal("ticket_price") });
        return list;
    }

    public (int Rows, int SeatsPerRow) GetHallLayout(int hallId)
    {
        using var con = Database.GetConnection(); con.Open(); using var cmd = new MySqlCommand("SELECT row_count,seats_per_row FROM halls WHERE id=@id", con); cmd.Parameters.AddWithValue("@id", hallId);
        using var r = cmd.ExecuteReader(); if (!r.Read()) throw new InvalidOperationException("Salon bulunamadı."); return (r.GetInt32(0), r.GetInt32(1));
    }

    public HashSet<string> GetReservedSeats(int sessionId)
    {
        var result = new HashSet<string>(); using var con = Database.GetConnection(); con.Open(); using var cmd = new MySqlCommand("SELECT seat_code FROM reservations WHERE session_id=@id AND status='Aktif'", con); cmd.Parameters.AddWithValue("@id", sessionId); using var r = cmd.ExecuteReader(); while (r.Read()) result.Add(r.GetString(0)); return result;
    }


    public void Reserve(
        int userId,
        Session session,
        string seatCode,
        decimal? customPrice = null)
    {
        Reserve(
            userId,
            session,
            new Dictionary<string, decimal>
            {
                [seatCode] = customPrice ?? session.TicketPrice
            });
    }

    public void Reserve(
        int userId,
        Session session,
        IReadOnlyDictionary<string, decimal> seatPrices)
    {
        if (seatPrices == null || seatPrices.Count == 0)
            throw new InvalidOperationException("Lütfen en az bir koltuk seçin.");

        var items = seatPrices
            .Select(x => new
            {
                Seat = x.Key?.Trim(),
                Price = x.Value
            })
            .ToList();

        if (items.Any(x => string.IsNullOrWhiteSpace(x.Seat)))
            throw new InvalidOperationException("Geçersiz koltuk kodu.");

        if (items.Select(x => x.Seat)
            .Distinct(StringComparer.OrdinalIgnoreCase).Count() != items.Count)
            throw new InvalidOperationException("Aynı koltuk birden fazla seçilemez.");

        var createdReservations = new List<(long Id, string Seat, decimal Price)>();

        using var con = Database.GetConnection();
        con.Open();

        using var tx = con.BeginTransaction();

        try
        {
            
            using var sessionLock = new MySqlCommand(
                "SELECT id FROM sessions WHERE id=@id FOR UPDATE",
                con, tx);

            sessionLock.Parameters.AddWithValue("@id", session.Id);

            if (sessionLock.ExecuteScalar() == null)
                throw new InvalidOperationException("Seans bulunamadı.");

            foreach (var item in items)
            {
                using var check = new MySqlCommand(
                    @"SELECT id FROM reservations
                  WHERE session_id=@session
                  AND seat_code=@seat
                  AND status='Aktif'
                  LIMIT 1",
                    con, tx);

                check.Parameters.AddWithValue("@session", session.Id);
                check.Parameters.AddWithValue("@seat", item.Seat);

                if (check.ExecuteScalar() != null)
                    throw new InvalidOperationException(
                        $"{item.Seat} koltuğu başka bir kullanıcı tarafından rezerve edilmiş.");

                using var insert = new MySqlCommand(
                    @"INSERT INTO reservations
                  (user_id, session_id, seat_code, price, status)
                  VALUES
                  (@user, @session, @seat, @price, 'Aktif');
                  SELECT LAST_INSERT_ID();",
                    con, tx);

                insert.Parameters.AddWithValue("@user", userId);
                insert.Parameters.AddWithValue("@session", session.Id);
                insert.Parameters.AddWithValue("@seat", item.Seat);
                insert.Parameters.AddWithValue("@price", item.Price);

                long id = Convert.ToInt64(insert.ExecuteScalar());

                createdReservations.Add((id, item.Seat, item.Price));
            }

            tx.Commit();
        }
        catch
        {
            tx.Rollback();
            throw;
        }

       
        var (userEmail, userName) = GetUserContact(userId);
        var emailErrors = new List<string>();

        if (!string.IsNullOrWhiteSpace(userEmail))
        {
            foreach (var reservation in createdReservations)
            {
                try
                {
                    _emailService.SendReservationCreated(
                        userEmail,
                        userName,
                        (int)reservation.Id,
                        session.PlayTitle,
                        session.HallName,
                        session.StartsAt,
                        reservation.Seat,
                        reservation.Price);
                }
                catch (Exception ex)
                {
                    emailErrors.Add(reservation.Seat + ": " + ex.Message);
                }
            }
        }

        if (emailErrors.Count > 0)
        {
            System.Windows.Forms.MessageBox.Show(
                "Rezervasyonlar oluşturuldu ancak bazı e-postalar gönderilemedi:\n" +
                string.Join("\n", emailErrors),
                "E-posta Bilgilendirmesi",
                System.Windows.Forms.MessageBoxButtons.OK,
                System.Windows.Forms.MessageBoxIcon.Warning);
        }
    }



    public List<Reservation> GetReservations(int userId)
    {
        var list = new List<Reservation>(); using var con = Database.GetConnection(); con.Open();
        using var cmd = new MySqlCommand("SELECT r.id,p.title,h.name,s.starts_at,r.seat_code,r.price,r.status FROM reservations r JOIN sessions s ON s.id=r.session_id JOIN plays p ON p.id=s.play_id JOIN halls h ON h.id=s.hall_id WHERE r.user_id=@user ORDER BY s.starts_at DESC", con); cmd.Parameters.AddWithValue("@user", userId); using var r = cmd.ExecuteReader();
        while (r.Read()) list.Add(new Reservation { Id = r.GetInt32(0), PlayTitle = r.GetString(1), HallName = r.GetString(2), StartsAt = r.GetDateTime(3), SeatCode = r.GetString(4), Price = r.GetDecimal(5), Status = r.GetString(6) }); return list;
    }

    public List<Reservation> GetAllReservations()
    {
        var list = new List<Reservation>();

        using var con = Database.GetConnection();
        con.Open();

        using var cmd = new MySqlCommand(
            @"SELECT r.id, p.title, h.name, s.starts_at,
                 r.seat_code, r.price, r.status
          FROM reservations r
          JOIN sessions s ON s.id = r.session_id
          JOIN plays p ON p.id = s.play_id
          JOIN halls h ON h.id = s.hall_id
          ORDER BY s.starts_at DESC", con);

        using var r = cmd.ExecuteReader();

        while (r.Read())
        {
            list.Add(new Reservation
            {
                Id = r.GetInt32(0),
                PlayTitle = r.GetString(1),
                HallName = r.GetString(2),
                StartsAt = r.GetDateTime(3),
                SeatCode = r.GetString(4),
                Price = r.GetDecimal(5),
                Status = r.GetString(6)
            });
        }

        return list;
    }


    public void CancelReservationByAdmin(int reservationId)
    {
        using var con = Database.GetConnection();
        con.Open();

        using var cmd = new MySqlCommand(
            "UPDATE reservations SET status='İptal' WHERE id=@id AND status='Aktif'",
            con);

        cmd.Parameters.AddWithValue("@id", reservationId);

        if (cmd.ExecuteNonQuery() == 0)
            throw new InvalidOperationException(
                "Rezervasyon bulunamadı veya zaten iptal edilmiş.");
    }



    public void CancelReservation(int reservationId, int userId)
    {
        string? playTitle = null;
        string? hallName = null;
        DateTime startsAt = default;
        string? seatCode = null;
        decimal price = 0;
        string? userEmail = null;
        string? userName = null;

        using var con = Database.GetConnection(); con.Open();

        using (var infoCmd = new MySqlCommand("SELECT r.seat_code, r.price, p.title, h.name, s.starts_at, u.email, u.full_name FROM reservations r JOIN sessions s ON s.id=r.session_id JOIN plays p ON p.id=s.play_id JOIN halls h ON h.id=s.hall_id JOIN users u ON u.id=r.user_id WHERE r.id=@id AND r.user_id=@user AND r.status='Aktif'", con))
        {
            infoCmd.Parameters.AddWithValue("@id", reservationId);
            infoCmd.Parameters.AddWithValue("@user", userId);
            using var reader = infoCmd.ExecuteReader();
            if (reader.Read())
            {
                seatCode = reader.GetString("seat_code");
                price = reader.GetDecimal("price");
                playTitle = reader.GetString("title");
                hallName = reader.GetString("name");
                startsAt = reader.GetDateTime("starts_at");
                userEmail = reader.IsDBNull(reader.GetOrdinal("email")) ? null : reader.GetString("email");
                userName = reader.IsDBNull(reader.GetOrdinal("full_name")) ? null : reader.GetString("full_name");
            }
        }

        using var cmd = new MySqlCommand("UPDATE reservations SET status='İptal' WHERE id=@id AND user_id=@user AND status='Aktif'", con); cmd.Parameters.AddWithValue("@id", reservationId); cmd.Parameters.AddWithValue("@user", userId); if (cmd.ExecuteNonQuery() == 0) throw new InvalidOperationException("Rezervasyon iptal edilemedi.");

        try
        {
            if (!string.IsNullOrWhiteSpace(userEmail) && playTitle != null && hallName != null && seatCode != null)
            {
                _emailService.SendReservationCancelled(
                    userEmail,
                    userName ?? "",
                    reservationId,
                    playTitle,
                    hallName,
                    startsAt,
                    seatCode,
                    price);
            }
        }
        catch (Exception ex)
        {
            System.Windows.Forms.MessageBox.Show(
                "Rezervasyonunuz iptal edildi ancak iptal bilgilendirme e-postası gönderilemedi:\n" + ex.Message,
                "E-posta Bilgilendirmesi",
                System.Windows.Forms.MessageBoxButtons.OK,
                System.Windows.Forms.MessageBoxIcon.Warning);
        }
    }

    private static (string Email, string Name) GetUserContact(int userId)
    {
        try
        {
            using var con = Database.GetConnection();
            con.Open();
            using var cmd = new MySqlCommand("SELECT email, full_name FROM users WHERE id = @id", con);
            cmd.Parameters.AddWithValue("@id", userId);
            using var r = cmd.ExecuteReader();
            if (r.Read())
            {
                string email = r.IsDBNull(0) ? "" : r.GetString(0);
                string name = r.IsDBNull(1) ? "" : r.GetString(1);
                return (email, name);
            }
        }
        catch { }
        return ("", "");
    }
}