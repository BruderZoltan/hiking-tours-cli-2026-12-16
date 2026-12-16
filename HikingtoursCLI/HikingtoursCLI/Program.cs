using HikingtoursCLI;

List<Tour> tours = [];

const string FilePath = "..\\..\\..\\data\\tours.csv";

using StreamReader sr  = new(FilePath);
_ = sr.ReadLine();
while (!sr.EndOfStream)
{
    var tmp = sr.ReadLine().Split(',');
    tours.Add(new() 
    {
        Nev = tmp[0],
        Hegyseg = tmp[1],
        Datum = DateTime.Parse(tmp[2]),
        Tav_km = float.Parse(tmp[3].Replace('.', ',')),
        Szint_m = int.Parse(tmp[4]),
        Letszam = int.Parse(tmp[5]),
        Vezeto = tmp[6]

    });
}

var count = tours.Count();
Console.WriteLine($"1. feladat: Turak szama: {count} db");

var all = tours.Sum(p => p.Letszam);
Console.WriteLine($"2. feladat: Összes résztvevő: {all} fő");

var longest = tours.MaxBy(p => p.Tav_km);
Console.WriteLine($"3. feladat: A leghosszabb túra: {longest}");

var avg = Math.Round(tours.Average(p => p.Tav_km), 2);
Console.WriteLine($" 4. feladat: Az átlagos táv: {avg} km");

var over30 = tours.Any(p => p.Letszam > 30);
if ( over30)
{
    Console.WriteLine(" 5. feladat: Volt olyan tura melyen 30-nal tobben voltak");
}
else
{
    Console.WriteLine(" 5. feladat: Nem volt olyan tura ahol tobben voltak mint 30");
}

Console.WriteLine("6. feladat: A legfeljebb 10 km-es túrák:");
var max10 = tours.FindAll(p => p.Tav_km < 10);
for (int i = 0; i < max10.Count(); i++)
{
    Console.WriteLine($"\n\t{max10}");
}
