using SatelliteDB.Data;
using SatelliteDB.Models;

using var db = new AppDbContext();
db.Database.EnsureCreated();

// Добавление тестового спутника
db.Satellites.Add(new Satellite
{
    Name = "GPS IIR-1",
    Country = "USA",
    LaunchDate = new DateTime(1997, 7, 23),
    Orbit = "Medium Earth Orbit",
    Status = "Active"
});
db.SaveChanges();

// Вывод всех спутников
foreach (var sat in db.Satellites)
{
    Console.WriteLine($"{sat.Name} ({sat.Country}) - {sat.Status}");
}
