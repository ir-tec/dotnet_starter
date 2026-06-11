using System.ComponentModel.DataAnnotations;

namespace GameStore.models;



public class User
{
    public int Id { get; set; }
    [Required] public string Username { get; set; } = null!;
    [Required][EmailAddress] public string Email { get; set; } = null!;
    [Required] public string PasswordHash { get; set; } = null!;
    public string Role { get; set; } = "User"; 
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}