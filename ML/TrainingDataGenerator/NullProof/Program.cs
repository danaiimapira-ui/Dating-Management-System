using System.Globalization;
using Microsoft.VisualBasic.FileIO;
using DateConnect.Matching;

CultureInfo inv = CultureInfo.InvariantCulture;

MatchProfile real = new MatchProfile();
using (TextFieldParser parser = new TextFieldParser(args[0]))
{
    parser.SetDelimiters(",");
    parser.HasFieldsEnclosedInQuotes = true;
    parser.ReadFields();
    while (!parser.EndOfData)
    {
        string[] f = parser.ReadFields()!;
        if (f[0] != "3") continue;
        real.UserId = 3;
        real.Age = int.Parse(f[1]);
        real.Gender = f[2];
        real.MinAgePref = int.Parse(f[3]);
        real.MaxAgePref = int.Parse(f[4]);
        real.Interests = f[5];
        real.Bio = f[6];
        real.LocationName = f[8];
        real.Latitude = Convert.ToDouble(decimal.Parse(f[9], inv));
        real.Longitude = Convert.ToDouble(decimal.Parse(f[10], inv));
    }
}

MatchProfile pretend = new MatchProfile
{
    UserId = 999,
    Age = 25,
    Gender = "Male",
    MinAgePref = 21,
    MaxAgePref = 30,
    Interests = "",
    Bio = "",
    LocationName = "Grand Baie",
    Latitude = -20.0126,
    Longitude = 57.5805
};

CompatibilityResult result = new WeightedMatchingStrategy().Calculate(pretend, real);

string Show(double? v) => v.HasValue ? v.Value.ToString("0.######", inv) : "null";
Console.WriteLine($"Real profile: User {real.UserId}, age {real.Age}, wants {real.MinAgePref}-{real.MaxAgePref}, interests \"{real.Interests}\", {real.LocationName}");
Console.WriteLine($"Pretend profile: User 999, age 25, wants 21-30, interests \"\", bio \"\", Grand Baie");
Console.WriteLine();
Console.WriteLine("Step 1 - WeightedMatchingStrategy.Calculate returns:");
Console.WriteLine($"  InterestScore = {Show(result.InterestScore)}");
Console.WriteLine($"  AgeScore      = {Show(result.AgeScore)}");
Console.WriteLine($"  BioScore      = {Show(result.BioScore)}");
Console.WriteLine($"  LocationScore = {Show(result.LocationScore)}");
Console.WriteLine($"  BaseScore     = {result.BaseScore:0.####}");

float interest = result.InterestScore.HasValue ? (float)result.InterestScore.Value : 0.2f;
float age = result.AgeScore.HasValue ? (float)result.AgeScore.Value : 0.2f;
float bio = result.BioScore.HasValue ? (float)result.BioScore.Value : 0.2f;
float location = result.LocationScore.HasValue ? (float)result.LocationScore.Value : 0.2f;

Console.WriteLine();
Console.WriteLine("Step 2 - the same lines as MatchRepository.LoadTrainingDataAsync turn them into:");
Console.WriteLine($"  InterestScore = {interest.ToString("0.######", inv)}");
Console.WriteLine($"  AgeScore      = {age.ToString("0.######", inv)}");
Console.WriteLine($"  BioScore      = {bio.ToString("0.######", inv)}");
Console.WriteLine($"  LocationScore = {location.ToString("0.######", inv)}");

double expectedBase = (0.35 * 0.2 + 0.20 * result.AgeScore!.Value + 0.25 * 0.2 + 0.20 * result.LocationScore!.Value) * 100;
Console.WriteLine();
Console.WriteLine($"Step 3 - BaseScore check with missing factors counted as {WeightedMatchingStrategy.MissingFactorValue}:");
Console.WriteLine($"  (0.35*0.2 + 0.20*{age.ToString("0.####", inv)} + 0.25*0.2 + 0.20*{location.ToString("0.####", inv)}) * 100 = {expectedBase:0.####} | program {result.BaseScore:0.####} | equal: {Math.Abs(expectedBase - result.BaseScore) < 1e-9}");
