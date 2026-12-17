using CarRental.Shared.Enums;
namespace CarRental.Users.Models;
public sealed record UserProfile(Guid Id, string Username, UserRole Role);
