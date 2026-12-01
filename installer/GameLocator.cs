using System.Text.RegularExpressions;

namespace P2CN.Installer;

/// <summary>定位《瘟疫2》安装目录（含 Pathologic_Data 的目录）。</summary>
internal static class GameLocator
{
    private const string SteamFolderName = "Pathologic";

    public static bool IsGameDir(string dir) =>
        File.Exists(Path.Combine(dir, "Pathologic_Data", "sharedassets0.assets"))
        && Directory.Exists(Path.Combine(dir, "Data", "VirtualMachine"));

    public static string? Resolve(string? explicitPath)
    {
        if (explicitPath is not null)
            return IsGameDir(explicitPath) ? Path.GetFullPath(explicitPath) : null;

        var found = Candidates().Select(Path.GetFullPath).FirstOrDefault(IsGameDir);
        if (found is not null || Console.IsInputRedirected)
            return found;

        Console.Write("请输入游戏目录（含 Pathologic.exe 的文件夹）：");
        var typed = Console.ReadLine()?.Trim().Trim('"');
        return !string.IsNullOrEmpty(typed) && IsGameDir(typed) ? Path.GetFullPath(typed) : null;
    }

    private static IEnumerable<string> Candidates()
    {
        yield return AppContext.BaseDirectory;
        yield return Directory.GetCurrentDirectory();
        var parent = Directory.GetParent(AppContext.BaseDirectory.TrimEnd(Path.DirectorySeparatorChar));
        if (parent is not null)
            yield return parent.FullName;

        foreach (var library in SteamLibraries())
            yield return Path.Combine(library, "steamapps", "common", SteamFolderName);
    }

    private static IEnumerable<string> SteamLibraries()
    {
        var home = Environment.GetFolderPath(Environment.SpecialFolder.UserProfile);
        string[] steamRoots =
        [
            @"C:\Program Files (x86)\Steam",
            @"C:\Program Files\Steam",
            Path.Combine(home, ".local", "share", "Steam"),
            Path.Combine(home, ".steam", "steam"),
            Path.Combine(home, "Library", "Application Support", "Steam"),
        ];
        foreach (var root in steamRoots.Where(Directory.Exists))
        {
            yield return root;
            var vdf = Path.Combine(root, "steamapps", "libraryfolders.vdf");
            if (!File.Exists(vdf))
                continue;
            foreach (Match m in Regex.Matches(File.ReadAllText(vdf), "\"path\"\\s+\"([^\"]+)\""))
                yield return m.Groups[1].Value.Replace(@"\\", @"\");
        }
    }
}
