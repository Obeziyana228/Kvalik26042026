using System;

namespace Kvalik26.Models;

public class Service
{
    public int Id { get; set; }
    public int CollectionId { get; set; }
    public int CategoryId { get; set; }
    public string Name { get; set; } = null!;
    public string Description { get; set; } = null!;
    public decimal Price { get; set; }
    public DateTime UpdatedAt { get; set; }

    public Collection? Collection { get; set; }
    public Category? Category { get; set; }

    // Возвращает путь к картинке на основе категории и Id
    public string ImagePath
    {
        get
        {
            if (CategoryId == 1) // Кастомизация
            {
                var num = ((Id - 1) % 12) + 1;
                return $"avares://Kvalik26/Assets/Images/Pr{num}.jpg";
            }
            else if (CategoryId == 2) // Косплей
            {
                var num = ((Id - 1) % 7) + 1;
                return $"avares://Kvalik26/Assets/Images/KL{num}.jpg";
            }
            return "";
        }
    }
}
