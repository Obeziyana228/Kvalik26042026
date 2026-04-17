namespace Kvalik26.Models;

public class Master
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public int QualificationId { get; set; }

    public User? User { get; set; }
    public Qualification? Qualification { get; set; }
}
