using System;

namespace Kvalik26.Models;

public class User
{
    public int Id { get; set; }
    public int RoleId { get; set; }
    public string FirstName { get; set; } = null!;
    public string LastName { get; set; } = null!;
    public string Login { get; set; } = null!;
    public string PasswordHash { get; set; } = null!;
    public decimal Balance { get; set; }
    public DateTime CreatedAt { get; set; }

    public Role? Role { get; set; }
}
