using System;

namespace Kvalik26.Models;

public class Review
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public int? ServiceId { get; set; }
    public int? MasterId { get; set; }
    public int Rating { get; set; }
    public string Comment { get; set; } = null!;
    public DateTime CreatedAt { get; set; }
}
