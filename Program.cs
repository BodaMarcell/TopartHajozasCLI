using System.Reflection.Metadata;
using System.Security.Authentication.ExtendedProtection;

List<Cruise> routes = [];

#region file beolvasása
#nullable disable
const string FilePath = "..\\..\\..\\data\\cruises.csv";
using StreamReader sr = new(FilePath);
_ = sr.ReadLine();
while (!sr.EndOfStream)
{
    var tmp = sr.ReadLine().Split(';');
    routes.Add(new()
    {
        Date = DateTime.Parse(tmp[0]),
        Name = tmp[1],
        Dockyard = tmp[2],
        Distance = float.Parse(tmp[3].Replace('.', ',')),
        Minutes = int.Parse(tmp[4]),
        PassangersCount = int.Parse(tmp[5]),
        Capitan = tmp[6]
    });
}
#endregion

var cruiseCount = routes.Count();
Console.WriteLine($"1. feladat:Járatok száma{cruiseCount}db");

var sumPassangers = routes.Sum(r => r.PassangersCount);
Console.WriteLine($"2. feladat: Összes utas: {sumPassangers} fő");

var mostPasCruise = routes.MaxBy(r => r.PassangersCount);
Console.Write($"3. feladat: {mostPasCruise}");

var avgLength = routes.Average(r => r.Distance);
Console.WriteLine($"\n 4. feladat: Az átlagos táv: {Math.Round(avgLength,2)} km");

var anyLongCruise = routes.Any(r => r.Minutes > 180);
Console.WriteLine($"5. feladat: {(anyLongCruise ? "Volt olyan járat, amely 180 percnél tovább tartott." : "Nem volt olyan járat, amely 180 percnél tovább tartott.")}");

var least30km = routes.Where(r => r.Distance > 30).OrderByDescending(r => r.Distance);
Console.WriteLine($"6. feladat: A legalább 30km-es járatok:");
foreach (var route in least30km)
{
    Console.WriteLine($"\t{route.Name}: {route.Distance}");
}

var shipsByDockyard = routes
    .GroupBy(r => r.Dockyard)
    .Select(g => new
    {
        Dockyard = g.Key,
        ShipCount = g.Count(),
    })
    .OrderBy(d => d.Dockyard).OrderByDescending(s => s.ShipCount);

Console.WriteLine("7. feladat: kikötőnként a járatok száma:");
foreach (var item in shipsByDockyard)
{
    Console.WriteLine($"\t{item.Dockyard}: {item.ShipCount} db ");

}

var passangersByDockyard = routes
    .GroupBy(r => r.Dockyard)
    .Select(g => new
    {
        Dockyard = g.Key,
        PassangerCount = g.Sum( g => g.PassangersCount),
    })
    .OrderByDescending(p => p.PassangerCount);

Console.WriteLine("8. feladat: kikötőnként az utasok száma:");
foreach (var item in passangersByDockyard)
{
    Console.WriteLine($"\t{item.Dockyard}: {item.PassangerCount} db ");

}

var lrbc = routes
    .GroupBy(r => r.Capitan)
    .Select(g => new
    {
        Capitan = g.Key,
        RName = g.Select(g => g.Name),
        longestRoute = g.Max(g => g.Distance),
    })
    .OrderBy(p => p.Capitan);

Console.WriteLine("9. feladat: Kapitányonként a leghosszabb járat:");
foreach (var item in lrbc)
{
    Console.WriteLine($"\t{item.Capitan}: {item.RName} ({Math.Round(item.longestRoute,1)}km) ");

}