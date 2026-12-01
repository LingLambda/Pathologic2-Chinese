using System.Text;

namespace P2CN.Installer;

/// <summary>安装/卸载：复制译文、登记语言、修补字体。</summary>
internal static class Patcher
{
    public const string Language = "ChineseSimplified";
    private const string LanguageNameKey = "{UI.Menu.Main.Settings.Language." + Language + "}";
    private const string LanguageName = "简体中文";

    private static readonly string Localizations = Path.Combine("Pathologic_Data", "StreamingAssets", "Localizations");

    /// <summary>补丁携带的译文文件（相对游戏根目录）。</summary>
    public static readonly string[] TextFiles =
    [
        Path.Combine("Data", "VirtualMachine", "PathologicSandbox", "Localizations", Language + ".txt"),
        Path.Combine("Data", "VirtualMachine", "PathologicHaruspexIntro", "Localizations", Language + ".txt"),
        Path.Combine("Data", "VirtualMachine", "PathologicPlagueIntro", "Localizations", Language + ".txt"),
        Path.Combine(Localizations, Language + ".txt"),
        Path.Combine(Localizations, "Subtitles_" + Language + ".txt"),
    ];

    /// <summary>需要登记本语言的列表文件。</summary>
    private static readonly string[] LanguageLists = ["Languages.txt", "Subtitles.txt"];

    /// <summary>其他语言的界面文件：追加本语言的显示名称，否则设置菜单里会显示原始键名。</summary>
    private static readonly string[] OtherUiFiles = ["English.txt", "Russian.txt", "Portuguese.txt"];

    public static void Install(string game, string payload)
    {
        Step("复制译文文件");
        foreach (var rel in TextFiles)
        {
            var src = Path.Combine(payload, rel);
            var dst = Path.Combine(game, rel);
            if (!File.Exists(src))
                throw new FileNotFoundException($"补丁文件缺失：{rel}（请完整解压补丁包）", src);
            if (Path.GetFullPath(src) != Path.GetFullPath(dst))
                File.Copy(src, dst, overwrite: true);
            Console.WriteLine($"  {rel}");
        }

        Step("登记语言");
        foreach (var list in LanguageLists)
            EditTextFile(Path.Combine(game, Localizations, "Data", list), lines =>
            {
                lines.RemoveAll(l => l.Length == 0);
                if (!lines.Contains(Language))
                    lines.Add(Language);
                Console.WriteLine($"  {list}: {string.Join(", ", lines)}");
            });
        foreach (var ui in OtherUiFiles)
            EditTextFile(Path.Combine(game, Localizations, ui), lines =>
            {
                if (!lines.Any(l => l.StartsWith(LanguageNameKey + " ")))
                    lines.Add($"{LanguageNameKey} {LanguageName}");
            });

        Step("修补字体（sharedassets0.assets，约需半分钟）");
        FontPatcher.Install(game, Path.Combine(payload, "fonts"));
    }

    public static void Uninstall(string game)
    {
        Step("还原字体");
        FontPatcher.Uninstall(game);

        Step("移除语言登记");
        foreach (var list in LanguageLists)
            EditTextFile(Path.Combine(game, Localizations, "Data", list), lines => lines.RemoveAll(l => l == Language));
        foreach (var ui in OtherUiFiles)
            EditTextFile(Path.Combine(game, Localizations, ui), lines => lines.RemoveAll(l => l.StartsWith(LanguageNameKey + " ")));

        Step("删除译文文件");
        foreach (var rel in TextFiles)
        {
            var path = Path.Combine(game, rel);
            if (File.Exists(path))
                File.Delete(path);
        }
    }

    private static void Step(string text) => Console.WriteLine($"\n== {text}");

    /// <summary>按原编码（UTF-8 / UTF-16，保留 BOM 与换行风格）读改写文本文件。</summary>
    private static void EditTextFile(string path, Action<List<string>> edit)
    {
        if (!File.Exists(path))
            return;
        var bytes = File.ReadAllBytes(path);
        Encoding encoding = bytes is [0xFF, 0xFE, ..] ? new UnicodeEncoding(false, true)
            : bytes is [0xFE, 0xFF, ..] ? new UnicodeEncoding(true, true)
            : new UTF8Encoding(bytes is [0xEF, 0xBB, 0xBF, ..]);
        var text = encoding.GetString(bytes, encoding.Preamble.Length, bytes.Length - encoding.Preamble.Length);
        var newline = text.Contains("\r\n") ? "\r\n" : "\n";
        var trailing = text.EndsWith(newline);
        var lines = text.Split(newline).ToList();
        if (trailing)
            lines.RemoveAt(lines.Count - 1);

        var before = string.Join(newline, lines);
        edit(lines);
        var after = string.Join(newline, lines);
        if (after == before)
            return;

        using var stream = File.Create(path);
        stream.Write(encoding.Preamble);
        stream.Write(encoding.GetBytes(after + (trailing ? newline : "")));
    }
}
