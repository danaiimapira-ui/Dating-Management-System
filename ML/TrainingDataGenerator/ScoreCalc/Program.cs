using System.Globalization;
using Microsoft.VisualBasic.FileIO;
using DateConnect.Matching;

CultureInfo inv = CultureInfo.InvariantCulture;
string csvPath = args[0];
string outPath = args[1];

List<MatchProfile> profiles = new List<MatchProfile>();
using (TextFieldParser parser = new TextFieldParser(csvPath))
{
    parser.SetDelimiters(",");
    parser.HasFieldsEnclosedInQuotes = true;
    parser.ReadFields();
    while (!parser.EndOfData)
    {
        string[] f = parser.ReadFields()!;
        MatchProfile p = new MatchProfile();
        p.UserId = int.Parse(f[0]);
        p.Age = int.Parse(f[1]);
        p.Gender = f[2];
        p.MinAgePref = int.Parse(f[3]);
        p.MaxAgePref = int.Parse(f[4]);
        p.Interests = f[5];
        p.Bio = f[6];
        p.LocationName = f[8];
        p.Latitude = Convert.ToDouble(decimal.Parse(f[9], inv));
        p.Longitude = Convert.ToDouble(decimal.Parse(f[10], inv));
        foreach (string g in f[11].Split(';')) p.PreferredGenders.Add(g);
        profiles.Add(p);
    }
}

bool Accepts(MatchProfile a, MatchProfile b)
{
    for (int i = 0; i < a.PreferredGenders.Count; i++)
        if (string.Equals(a.PreferredGenders[i], b.Gender, StringComparison.OrdinalIgnoreCase)) return true;
    return false;
}

WeightedMatchingStrategy strategy = new WeightedMatchingStrategy();
List<string> lines = new List<string> { "UserA,UserB,InterestScore,AgeScore,BioScore,LocationScore,OverallScore" };
List<double[]> scores = new List<double[]>();
int[] nullCounts = new int[4];
int asymmetric = 0;

for (int i = 0; i < profiles.Count; i++)
{
    for (int j = i + 1; j < profiles.Count; j++)
    {
        MatchProfile a = profiles[i], b = profiles[j];
        if (!(Accepts(a, b) && Accepts(b, a))) continue;

        CompatibilityResult r = strategy.Calculate(a, b);
        double?[] raw = { r.InterestScore, r.AgeScore, r.BioScore, r.LocationScore };
        double[] s = new double[5];
        for (int k = 0; k < 4; k++)
        {
            if (!raw[k].HasValue) nullCounts[k]++;
            s[k] = raw[k] ?? 0.2;
        }
        s[4] = r.BaseScore;
        scores.Add(s);

        CompatibilityResult back = strategy.Calculate(b, a);
        if (Math.Abs(back.BaseScore - r.BaseScore) > 1e-9) asymmetric++;

        lines.Add(string.Join(",", a.UserId, b.UserId,
            s[0].ToString("0.######", inv), s[1].ToString("0.######", inv),
            s[2].ToString("0.######", inv), s[3].ToString("0.######", inv),
            s[4].ToString("0.####", inv)));
    }
}

File.WriteAllLines(outPath, lines);
Console.WriteLine($"Profiles loaded: {profiles.Count}");
Console.WriteLine($"Eligible pairs scored: {scores.Count}");
Console.WriteLine($"Null scores replaced by 0.2 (Interest, Age, Bio, Location): {string.Join(", ", nullCounts)}");
Console.WriteLine($"Pairs where Calculate(A,B) differs from Calculate(B,A): {asymmetric}");
Console.WriteLine();

string[] names = { "InterestScore", "AgeScore", "BioScore", "LocationScore", "OverallScore (0-100)" };
Console.WriteLine($"{"Score",-22}{"Min",8}{"Avg",8}{"Max",8}{"=0",7}{"=1",7}{"Out of range",14}");
for (int k = 0; k < 5; k++)
{
    double hi = k == 4 ? 100 : 1;
    IEnumerable<double> col = scores.Select(s => s[k]);
    int zeros = col.Count(v => v == 0);
    int ones = col.Count(v => v == hi);
    int outside = col.Count(v => v < 0 || v > hi);
    Console.WriteLine($"{names[k],-22}{col.Min(),8:0.000}{col.Average(),8:0.000}{col.Max(),8:0.000}{zeros,7}{ones,7}{outside,14}");
}

Console.WriteLine();
Console.WriteLine("Spread in buckets of 0.1 (counts per score, Overall divided by 100):");
Console.WriteLine($"{"Bucket",-12}{"Interest",10}{"Age",10}{"Bio",10}{"Location",10}{"Overall",10}");
for (int b = 0; b < 10; b++)
{
    double lo = b / 10.0, up = (b + 1) / 10.0;
    string label = b == 9 ? $"{lo:0.0}-1.0" : $"{lo:0.0}-<{up:0.0}";
    Console.Write($"{label,-12}");
    for (int k = 0; k < 5; k++)
    {
        int c = scores.Count(s => { double v = k == 4 ? s[k] / 100 : s[k]; return b == 9 ? v >= lo : v >= lo && v < up; });
        Console.Write($"{c,10}");
    }
    Console.WriteLine();
}

if (args.Length > 2)
{
    foreach (string pair in args.Skip(2))
    {
        int[] ids = pair.Split('-').Select(int.Parse).ToArray();
        MatchProfile a = profiles.First(p => p.UserId == ids[0]);
        MatchProfile b = profiles.First(p => p.UserId == ids[1]);
        CompatibilityResult r = strategy.Calculate(a, b);
        Console.WriteLine();
        Console.WriteLine($"=== Pair {a.UserId} - {b.UserId} ===");
        foreach (MatchProfile p in new[] { a, b })
        {
            Console.WriteLine($"  User {p.UserId}: age {p.Age}, wants {p.MinAgePref}-{p.MaxAgePref}, {p.LocationName} ({p.Latitude}, {p.Longitude})");
            Console.WriteLine($"    interest keys: {string.Join(" | ", Enumerable.Range(0, p.InterestKeys.Count).Select(x => p.InterestKeys[x]))}");
            var keys = p.BioWords.Keys();
            Console.WriteLine($"    bio words:     {string.Join(" ", Enumerable.Range(0, keys.Count).Select(x => keys[x] + "=" + p.BioWords.GetOrDefault(keys[x])))}");
        }
        Console.WriteLine($"  Program: Interest={r.InterestScore:0.######} Age={r.AgeScore:0.######} Bio={r.BioScore:0.######} Location={r.LocationScore:0.######} Distance={r.DistanceKm:0.###} km Overall={r.BaseScore:0.####}");
    }
}
