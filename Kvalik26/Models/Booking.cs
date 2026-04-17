using System;

namespace Kvalik26.Models;

public class Booking
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public int MasterId { get; set; }
    public int ServiceId { get; set; }
    public DateTime ScheduledAt { get; set; }
    public DateTime CreatedAt { get; set; }
    public string Status { get; set; } = null!;

    public User? User { get; set; }
    public Master? Master { get; set; }
    public Service? Service { get; set; }
}
