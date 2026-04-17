// Quick hash generator
using BCrypt.Net;
Console.WriteLine("admin123: " + BCrypt.Net.BCrypt.HashPassword("admin123"));
Console.WriteLine("moder123: " + BCrypt.Net.BCrypt.HashPassword("moder123"));
Console.WriteLine("master123: " + BCrypt.Net.BCrypt.HashPassword("master123"));
Console.WriteLine("user123: " + BCrypt.Net.BCrypt.HashPassword("user123"));
