using System.Text;

namespace P2CN.Installer;

internal static class Program
{
    private static int Main(string[] args)
    {
        Console.OutputEncoding = Encoding.UTF8;
        var noPause = args.Contains("--no-pause");
        var gameArg = args.FirstOrDefault(a => !a.StartsWith("--"));

        Console.WriteLine("《瘟疫2》(Pathologic 2) 简体中文补丁");
        Console.WriteLine();
        var uninstall = args.Contains("--uninstall");
        if (!uninstall && !args.Contains("--install") && !Console.IsInputRedirected)
        {
            Console.Write("请选择：1 = 安装/更新（默认），2 = 卸载 > ");
            uninstall = Console.ReadLine()?.Trim() == "2";
        }
        Console.WriteLine(uninstall ? "== 卸载" : "== 安装");
        var code = 1;
        try
        {
            var game = GameLocator.Resolve(gameArg);
            if (game is null)
            {
                Console.WriteLine("未找到游戏目录。请把本程序放到游戏根目录（与 Pathologic.exe 同级）运行，或在命令行参数中给出游戏目录。");
            }
            else
            {
                Console.WriteLine($"游戏目录：{game}");
                var payload = AppContext.BaseDirectory;
                if (uninstall)
                {
                    Patcher.Uninstall(game);
                    Console.WriteLine("\n卸载完成。");
                }
                else
                {
                    Patcher.Install(game, payload);
                    Console.WriteLine("\n安装完成。进入游戏后在 Settings → Language 中把 Text 和 Subtitles 选为“简体中文”。");
                    Console.WriteLine("Steam 更新或“验证游戏文件完整性”后需要重新运行本程序。");
                }
                code = 0;
            }
        }
        catch (Exception e)
        {
            Console.WriteLine($"\n出错：{e.Message}");
            Console.WriteLine(e);
        }

        if (!noPause && !Console.IsInputRedirected)
        {
            Console.WriteLine("\n按回车键退出……");
            Console.ReadLine();
        }
        return code;
    }
}
