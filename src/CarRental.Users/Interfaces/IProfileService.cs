using CarRental.Users.Models;
namespace CarRental.Users.Interfaces;
public interface IProfileService
{
UserProfile GetMyProfile();
void ChangePassword(string currentPassword, string newPassword);
}
