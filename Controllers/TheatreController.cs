using SahneO.Models;
using SahneO.Services;
using System.Collections.Generic;

namespace SahneO.Controllers;

public class TheatreController(TheatreService service)
{
    public List<Play> GetPlays()=>service.GetPlays();
    public List<Session> GetSessions(int playId)=>service.GetSessions(playId);
    public (int Rows,int SeatsPerRow) GetHallLayout(int hallId)=>service.GetHallLayout(hallId);
    public List<PlayComment> GetPlayComments(int playId) => service.GetPlayComments(playId);
    public void AddPlayComment(int playId, int userId, string commentText) => service.AddPlayComment(playId, userId, commentText);
    public void UpdatePlayComment(int commentId, int userId, string newText) => service.UpdatePlayComment(commentId, userId, newText);
    public void DeletePlayComment(int commentId, int userId) => service.DeletePlayComment(commentId, userId);
    public HashSet<string> GetReservedSeats(int sessionId)=>service.GetReservedSeats(sessionId);
    public void Reserve(int userId, Session session, Dictionary<string, decimal> seatPrices)
    => service.Reserve(userId, session, seatPrices);
    public List<Reservation> GetReservations(int userId)=>service.GetReservations(userId);
    public void CancelReservation(int reservationId,int userId)=>service.CancelReservation(reservationId,userId);
}
