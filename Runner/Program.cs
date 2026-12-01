using System.Diagnostics;
using System.Reflection;
using AdventOfCode;

// Usage:
//   Runner                 -> latest available day
//   Runner all             -> every day of every year
//   Runner <year>          -> all days of one year
//   Runner <year> <day>    -> a single day
// Input is read from Input/<year>/day<day>.txt.

var days = DiscoverDays();
if (days.Count == 0)
{
    Console.WriteLine("No IDay implementations found.");
    return 1;
}

IEnumerable<DayInfo> selection;
switch (args)
{
    case []:
        selection = [days[^1]];
        break;
    case ["all"]:
        selection = days;
        break;
    case [var y] when int.TryParse(y, out var year):
        selection = days.Where(d => d.Year == year);
        break;
    case [var y, var d] when int.TryParse(y, out var year) && int.TryParse(d, out var day):
        selection = days.Where(x => x.Year == year && x.Day == day);
        break;
    default:
        Console.WriteLine("Usage: Runner [all | <year> [<day>]]");
        return 1;
}

var selected = selection.ToList();
if (selected.Count == 0)
{
    Console.WriteLine($"No solution found for '{string.Join(' ', args)}'.");
    return 1;
}

foreach (var group in selected.GroupBy(d => d.Year))
{
    Console.WriteLine($"=== {group.Key} ===");
    foreach (var info in group)
    {
        Run(info);
    }
}

return 0;

static void Run(DayInfo info)
{
    Console.WriteLine($"Day {info.Day}");

    var inputPath = Path.Combine(AppContext.BaseDirectory, "Input", info.Year.ToString(), $"day{info.Day}.txt");
    if (!File.Exists(inputPath))
    {
        Console.WriteLine($"  Missing input: {Path.GetRelativePath(AppContext.BaseDirectory, inputPath)}");
        return;
    }

    var input = File.ReadAllText(inputPath);
    var solution = (IDay)Activator.CreateInstance(info.Type)!;

    RunPart("Part 1", () => solution.Part1(input));
    RunPart("Part 2", () => solution.Part2(input));
}

static void RunPart(string name, Func<Answer> part)
{
    var sw = Stopwatch.StartNew();
    try
    {
        var answer = part();
        Console.WriteLine($"  {name}: {answer,-20} ({sw.Elapsed.TotalMilliseconds:F1} ms)");
    }
    catch (NotImplementedException)
    {
        Console.WriteLine($"  {name}: not implemented yet");
    }
    catch (Exception ex)
    {
        Console.WriteLine($"  {name}: error - {ex.GetType().Name}: {ex.Message}");
    }
}

static List<DayInfo> DiscoverDays()
{
    // The year projects are referenced but never used directly in code, so the compiler
    // drops the reference - load the assemblies explicitly from the output directory.
    var assemblies = Directory.GetFiles(AppContext.BaseDirectory, "Year*.dll")
        .Select(path => Assembly.Load(AssemblyName.GetAssemblyName(path)));

    return assemblies
        .SelectMany(a => a.GetTypes())
        .Where(t => t is { IsClass: true, IsAbstract: false } && typeof(IDay).IsAssignableFrom(t))
        .Select(t => (Type: t, Attr: t.GetCustomAttribute<DayAttribute>()))
        .Where(x => x.Attr is not null)
        .Select(x => new DayInfo(x.Attr!.Year, x.Attr.Day, x.Type))
        .OrderBy(d => d.Year).ThenBy(d => d.Day)
        .ToList();
}

record DayInfo(int Year, int Day, Type Type);
