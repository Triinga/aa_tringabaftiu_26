using System.Diagnostics;
using System.Reflection;

int[] C = [5, 1, 2, 10, 6, 2];

Console.WriteLine("=== Task 1 ===");
Console.WriteLine($"{"call",-32}{"real value",12}{"real calls",12}");
var table = new (string Name, Func<long> Call)[]
{
    ("coinRowRec(C)",                 () => Dp.CoinRowRec(C)),
    ("coinRowRec(Array(20).fill(1))", () => Dp.CoinRowRec(Enumerable.Repeat(1, 20).ToArray())),
    ("coinRowMemo(C)",                () => Dp.CoinRowMemo(C)),
    ("coinRowMemo2(C)",               () => Dp.CoinRowMemo2(C)),
    ("coinRowMemo2([1,2,3])",         () => Dp.CoinRowMemo2([1, 2, 3])),
    ("coinRowMemo([1,2,3])",          () => Dp.CoinRowMemo([1, 2, 3])),
};
foreach (var (name, call) in table)
{
    Dp.ResetCalls();
    long value = call();
    Console.WriteLine($"{name,-32}{value,12}{Dp.GetCalls(),12}");
}

string Arr(int[]? a) => a is null ? "null" : "[" + string.Join(", ", a) + "]";
string Time(Action a) { var sw = Stopwatch.StartNew(); a(); return $"{sw.ElapsedMilliseconds} ms"; }

Console.WriteLine("\n=== coinRow ===");
Console.WriteLine($"coinRow(C)   -> {Dp.CoinRow(C)}   expected {{ value: 17, picked: [0, 3, 5] }}");
Console.WriteLine($"coinRow([])  -> {Dp.CoinRow([])}   expected {{ value: 0, picked: [] }}");
Console.WriteLine($"coinRow([7]) -> {Dp.CoinRow([7])}   expected {{ value: 7, picked: [0] }}");
var rnd = new Random(6);
int[] bigRow = Enumerable.Range(0, 1_000_000).Select(_ => rnd.Next(1, 100)).ToArray();
CoinRowResult bigR = null!;
string tRow = Time(() => bigR = Dp.CoinRow(bigRow));
bool rowOk = bigR.Picked.Zip(bigR.Picked.Skip(1)).All(p => p.Second - p.First >= 2)
             && bigR.Picked.Sum(i => (long)bigRow[i]) == bigR.Value;
Console.WriteLine($"coinRow(1,000,000 coins) -> value {bigR.Value}, valid picked: {rowOk}, {tRow}");

Console.WriteLine("\n=== changeMaking ===");
Console.WriteLine($"changeMaking([1, 3, 4], 6) -> {Arr(Dp.ChangeMaking([1, 3, 4], 6))}   expected [3, 3]");
Console.WriteLine($"changeMaking([1, 3, 6, 12, 24, 30], 48) -> {Arr(Dp.ChangeMaking([1, 3, 6, 12, 24, 30], 48))}   expected [24, 24]");
Console.WriteLine($"changeMaking([5, 10], 3) -> {Arr(Dp.ChangeMaking([5, 10], 3))}   expected null");
Console.WriteLine($"changeMaking([1, 3, 4], 0) -> {Arr(Dp.ChangeMaking([1, 3, 4], 0))}   expected []");
int[] E = [1, 2, 5, 10, 20, 50, 100, 200];
int[]? bigChange = null;
string tChange = Time(() => bigChange = Dp.ChangeMaking(E, 99_999));
Console.WriteLine($"changeMaking(E, 99999) -> {bigChange!.Length} coins, sum {bigChange.Sum()}, {tChange}");

Console.WriteLine("\n=== countWays ===");
Console.WriteLine($"countWays([1, 3, 4], 6) -> {Dp.CountWays([1, 3, 4], 6)}   expected 4");
Console.WriteLine($"countWays(E, 200) -> {Dp.CountWays(E, 200)}   expected 73682");
Console.WriteLine($"countWays([5, 10], 3) -> {Dp.CountWays([5, 10], 3)}   expected 0");
Console.WriteLine($"countWays(E, 0) -> {Dp.CountWays(E, 0)}   expected 1");
System.Numerics.BigInteger bigWays = 0;
string tWays = Time(() => bigWays = Dp.CountWays(E, 99_999));
Console.WriteLine($"countWays(E, 99999) -> {bigWays}, {tWays}");

Console.WriteLine("\n=== coinCollecting ===");
string[] B  = ["....o.", ".o.o..", "...o.o", "..o..o", "o...o."];
string[] B2 = ["....o.", ".o#o..", "..#o.o", "..o#.o", "o...o."];
var rB = Dp.CoinCollecting(B)!;
var rB2 = Dp.CoinCollecting(B2)!;
Console.WriteLine($"coinCollecting(B)  -> {rB}   max expected 5");
Console.WriteLine($"coinCollecting(B2) -> {rB2}   max expected 4");
Console.WriteLine($"coinCollecting(['.#', '#.']) -> {Dp.CoinCollecting([".#", "#."])?.ToString() ?? "null"}   expected null");
int Walk(string[] b, string path)
{
    int r = 0, s = 0, got = b[0][0] == 'o' ? 1 : 0;
    foreach (char m in path)
    {
        if (m == 'D') r++; else s++;
        if (b[r][s] == '#') return -1;
        if (b[r][s] == 'o') got++;
    }
    return r == b.Length - 1 && s == b[0].Length - 1 ? got : -1;
}
Console.WriteLine($"path check B : length {rB.Path.Length} (rows+cols-2 = 9), collects {Walk(B, rB.Path)}");
Console.WriteLine($"path check B2: length {rB2.Path.Length} (rows+cols-2 = 9), collects {Walk(B2, rB2.Path)}");
var rnd2 = new Random(9);
string[] bigBoard = Enumerable.Range(0, 400).Select(i => new string(Enumerable.Range(0, 400)
    .Select(j => (i + j == 0 || (i == 399 && j == 399)) ? '.' : rnd2.Next(10) switch { 0 => '#', < 4 => 'o', _ => '.' }).ToArray())).ToArray();
CoinCollectingResult? bigC = null;
string tColl = Time(() => bigC = Dp.CoinCollecting(bigBoard));
Console.WriteLine(bigC is null
    ? $"coinCollecting(400x400) -> null, {tColl}"
    : $"coinCollecting(400x400) -> max {bigC.Max}, path length {bigC.Path.Length}, walk collects {Walk(bigBoard, bigC.Path)}, {tColl}");

Console.WriteLine("\n=== inputs unchanged ===");
Console.WriteLine($"C = {Arr(C)}, E = {Arr(E)}, B[1] = '{B[1]}'");

Console.WriteLine("\n=== export check ===");
var exported = typeof(Dp).GetMethods(BindingFlags.Public | BindingFlags.Static | BindingFlags.DeclaredOnly)
                         .Select(m => m.Name).Distinct().ToArray();
Console.WriteLine(exported.Length);
Console.WriteLine(string.Join(", ", exported));
