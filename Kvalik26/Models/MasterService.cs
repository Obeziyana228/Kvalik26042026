namespace Kvalik26.Models;

public class MasterService
{
    public int Id { get; set; }
    public int MasterId { get; set; }
    public int ServiceId { get; set; }

    public Master? Master { get; set; }
    public Service? Service { get; set; }
}
