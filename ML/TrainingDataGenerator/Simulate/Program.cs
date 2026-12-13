using System.Globalization;

CultureInfo inv = CultureInfo.InvariantCulture;
string pairsPath = args[0];
string outPath = args[1];

const int Total = 1000;
const int Half = 500;
const double LowScore = 15;
const double HighScore = 50;
const double LowChance = 0.05;
const double HighChance = 0.95;
const double MaxPickiness = 0.10;

List<Pair> pairs = File.ReadAllLines(pairsPath).Skip(1)
    .Select(line => line.Split(','))
    .Select(f => new Pair(int.Parse(f[0]), int.Parse(f[1]),
        double.Parse(f[2], inv), double.Parse(f[3], inv), double.Parse(f[4], inv),
        double.Parse(f[5], inv), double.Parse(f[6], inv)))
    .ToList();

Random random = new Random(42);

for (int i = pairs.Count - 1; i > 0; i--)
{
    int j = random.Next(i + 1);
    (pairs[i], pairs[j]) = (pairs[j], pairs[i]);
}

Dictionary<int, int> viewerCount = new Dictionary<int, int>();
foreach (Pair p in pairs) { viewerCount[p.A] = 0; viewerCount[p.B] = 0; }

List<Decision> decisions = new List<Decision>();
HashSet<Pair> used = new HashSet<Pair>();

foreach (int cap in new[] { 14, 15 })
{
    foreach (Pair p in pairs)
    {
        if (decisions.Count == Total) break;
        if (used.Contains(p)) continue;
        bool aFirst = random.Next(2) == 0;
        int first = aFirst ? p.A : p.B;
        int second = aFirst ? p.B : p.A;
        int viewer;
        if (viewerCount[first] < cap) viewer = first;
        else if (viewerCount[second] < cap) viewer = second;
        else continue;
        viewerCount[viewer]++;
        used.Add(p);
        decisions.Add(new Decision { Pair = p, Viewer = viewer, Target = viewer == p.A ? p.B : p.A });
    }
}

Dictionary<int, double> pickiness = new Dictionary<int, double>();
foreach (int user in viewerCount.Keys.OrderBy(u => u))
    pickiness[user] = (random.NextDouble() * 2 - 1) * MaxPickiness;

foreach (Decision d in decisions)
{
    double baseChance = LowChance + (HighChance - LowChance) * (d.Pair.Overall - LowScore) / (HighScore - LowScore);
    d.Chance = Math.Clamp(baseChance + pickiness[d.Viewer], LowChance, HighChance);
    d.Roll = random.NextDouble();
    d.Liked = d.Roll < d.Chance;
}

int likesBefore = decisions.Count(d => d.Liked);
int flipped = 0;
if (likesBefore > Half)
{
    foreach (Decision d in decisions.Where(d => d.Liked).OrderBy(d => d.Chance - d.Roll).Take(likesBefore - Half))
    { d.Liked = false; flipped++; }
}
else if (likesBefore < Half)
{
    foreach (Decision d in decisions.Where(d => !d.Liked).OrderBy(d => d.Roll - d.Chance).Take(Half - likesBefore))
    { d.Liked = true; flipped++; }
}

DateTime start = new DateTime(2026, 11, 1, 0, 0, 0);
int secondsInNovember = 30 * 24 * 60 * 60;
foreach (Decision d in decisions)
    d.When = start.AddSeconds(random.Next(secondsInNovember));

List<Decision> ordered = decisions.OrderBy(d => d.When).ThenBy(d => d.Viewer).ToList();

List<string> lines = new List<string>
{
    "InterestScore,AgeScore,BioScore,LocationScore,Liked,ViewerUserID,TargetUserID,OverallScore,LikeChance,ActionDateTime"
};
foreach (Decision d in ordered)
{
    lines.Add(string.Join(",",
        ((float)d.Pair.Interest).ToString("0.######", inv),
        ((float)d.Pair.Age).ToString("0.######", inv),
        ((float)d.Pair.Bio).ToString("0.######", inv),
        ((float)d.Pair.Location).ToString("0.######", inv),
        d.Liked ? "true" : "false",
        d.Viewer, d.Target,
        d.Pair.Overall.ToString("0.####", inv),
        d.Chance.ToString("0.####", inv),
        d.When.ToString("yyyy-MM-dd HH:mm:ss", inv)));
}
File.WriteAllLines(outPath, lines);

int likes = decisions.Count(d => d.Liked);
List<int> perViewer = decisions.GroupBy(d => d.Viewer).Select(g => g.Count()).ToList();
int distinctPairs = decisions.Select(d => (Math.Min(d.Viewer, d.Target), Math.Max(d.Viewer, d.Target))).Distinct().Count();

Console.WriteLine($"Line: {LowChance:P0} at overall {LowScore} to {HighChance:P0} at overall {HighScore}, plus pickiness, clamped {LowChance:P0}-{HighChance:P0}");
Console.WriteLine($"Total decisions: {decisions.Count}");
Console.WriteLine($"Distinct pairs: {distinctPairs} | self-pairs: {decisions.Count(d => d.Viewer == d.Target)}");
Console.WriteLine($"Before balancing: {likesBefore} LIKE / {decisions.Count - likesBefore} PASS | decisions flipped: {flipped}");
Console.WriteLine($"After balancing:  {likes} LIKE / {decisions.Count - likes} PASS");
Console.WriteLine($"Viewers: {perViewer.Count} | decisions per viewer min {perViewer.Min()} max {perViewer.Max()}");
Console.WriteLine($"  viewers with 14: {perViewer.Count(c => c == 14)}, with 15: {perViewer.Count(c => c == 15)}, other: {perViewer.Count(c => c != 14 && c != 15)}");
Console.WriteLine($"Pickiness range: {pickiness.Values.Min():+0.000;-0.000} to {pickiness.Values.Max():+0.000;-0.000}");
Console.WriteLine($"Like chance range: {decisions.Min(d => d.Chance):0.000} to {decisions.Max(d => d.Chance):0.000}");
Console.WriteLine($"Average overall score: LIKE {decisions.Where(d => d.Liked).Average(d => d.Pair.Overall):0.00} | PASS {decisions.Where(d => !d.Liked).Average(d => d.Pair.Overall):0.00}");
Console.WriteLine($"Average of each score, LIKE vs PASS:");
Console.WriteLine($"  Interest {decisions.Where(d => d.Liked).Average(d => d.Pair.Interest):0.000} vs {decisions.Where(d => !d.Liked).Average(d => d.Pair.Interest):0.000}");
Console.WriteLine($"  Age      {decisions.Where(d => d.Liked).Average(d => d.Pair.Age):0.000} vs {decisions.Where(d => !d.Liked).Average(d => d.Pair.Age):0.000}");
Console.WriteLine($"  Bio      {decisions.Where(d => d.Liked).Average(d => d.Pair.Bio):0.000} vs {decisions.Where(d => !d.Liked).Average(d => d.Pair.Bio):0.000}");
Console.WriteLine($"  Location {decisions.Where(d => d.Liked).Average(d => d.Pair.Location):0.000} vs {decisions.Where(d => !d.Liked).Average(d => d.Pair.Location):0.000}");
Console.WriteLine($"Dates: {ordered.First().When:yyyy-MM-dd HH:mm:ss} to {ordered.Last().When:yyyy-MM-dd HH:mm:ss}");
Console.WriteLine();
Console.WriteLine("LIKE rate by overall score:");
foreach (var g in decisions.GroupBy(d => (int)(d.Pair.Overall / 10)).OrderBy(g => g.Key))
    Console.WriteLine($"  {g.Key * 10,2}-{g.Key * 10 + 9,2}: {g.Count(),4} decisions, {100.0 * g.Count(d => d.Liked) / g.Count(),5:0.0}% LIKE");

class Decision
{
    public required Pair Pair;
    public int Viewer;
    public int Target;
    public double Chance;
    public double Roll;
    public bool Liked;
    public DateTime When;
}

record Pair(int A, int B, double Interest, double Age, double Bio, double Location, double Overall);
