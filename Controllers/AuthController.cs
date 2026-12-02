using SahneO.Models;
using SahneO.Services;

namespace SahneO.Controllers;

public class AuthController(AuthService service)
{
    public User? Login(string email, string password) => service.Login(email, password);
    public (User? User, string? ErrorMessage) LoginWithDetails(string email, string password) => service.LoginWithDetails(email, password);
    public void Register(string name, string email, string password) => service.Register(name, email, password);
    public void UpdateProfile(int userId, string fullName, string email, string? newPassword) => service.UpdateProfile(userId, fullName, email, newPassword);
    public (bool Exists, string FullName) GetUserByEmail(string email) => service.GetUserByEmail(email);
    public void ResetPasswordByEmail(string email, string newPassword) => service.ResetPasswordByEmail(email, newPassword);
}