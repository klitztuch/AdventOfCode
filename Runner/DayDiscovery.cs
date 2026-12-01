using System.Reflection;
using AdventOfCode;

namespace Runner;

/// <summary>
/// Finds all <see cref="IDay"/> implementations marked with a <see cref="DayAttribute"/>.
/// </summary>
internal static class DayDiscovery
{
    /// <summary>
    /// Returns all discovered days, ordered by year and day.
    /// </summary>
    public static List<DayInfo> DiscoverDays()
    {
        return LoadYearAssembliesFromOutputDirectory()
            .SelectMany(a => a.GetTypes())
            .Where(t => t is { IsClass: true, IsAbstract: false } && typeof(IDay).IsAssignableFrom(t))
            .Select(t => (Type: t, Attr: t.GetCustomAttribute<DayAttribute>()))
            .Where(x => x.Attr is not null)
            .Select(x => new DayInfo(x.Attr!.Year, x.Attr.Day, x.Type))
            .OrderBy(d => d.Year).ThenBy(d => d.Day)
            .ToList();
    }

    /// <summary>
    /// The year projects are referenced but never used directly in code, so the compiler drops
    /// the references. Their assemblies therefore have to be loaded explicitly from the output directory.
    /// </summary>
    private static IEnumerable<Assembly> LoadYearAssembliesFromOutputDirectory()
    {
        return Directory.GetFiles(AppContext.BaseDirectory, "Year*.dll")
            .Select(path => Assembly.Load(AssemblyName.GetAssemblyName(path)));
    }
}
