using System;

namespace Kvalik26.Models;

public class QualificationRequest
{
    public int Id { get; set; }
    public int MasterId { get; set; }
    public string Status { get; set; } = null!; // "pending" | "approved" | "rejected"
    public DateTime CreatedAt { get; set; }

    public Master? Master { get; set; }
}
