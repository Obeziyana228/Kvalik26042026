using Avalonia.Media.Imaging;
using Avalonia.Platform;

namespace Kvalik26.Models;

public class ServiceCard
{
    public Service Service { get; }
    public Bitmap? Image { get; }

    public ServiceCard(Service service)
    {
        Service = service;
        Image = LoadImage(service);
    }

    private static Bitmap? LoadImage(Service service)
    {
        try
        {
            string? path = null;

            if (service.CategoryId == 1) // Кастомизация
            {
                var num = ((service.Id - 1) % 12) + 1;
                path = $"avares://Kvalik26/Assets/Images/Pr{num}.jpg";
            }
            else if (service.CategoryId == 2) // Косплей
            {
                var num = ((service.Id - 1) % 7) + 1;
                path = $"avares://Kvalik26/Assets/Images/KL{num}.jpg";
            }
            else // Праздничные — берём из Pr
            {
                var num = ((service.Id - 1) % 12) + 1;
                path = $"avares://Kvalik26/Assets/Images/Pr{num}.jpg";
            }

            if (path == null) return null;
            var stream = AssetLoader.Open(new Uri(path));
            return new Bitmap(stream);
        }
        catch
        {
            return null;
        }
    }
}
