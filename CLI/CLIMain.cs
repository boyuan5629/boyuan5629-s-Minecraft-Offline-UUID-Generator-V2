using BMOUG2.Core;
using static BMOUG2.Core.Toolset;
using Boyuan5629_codebase.Base;
using System.Text;
using System.Text.RegularExpressions;

namespace BMOUG2.CLI
{
    public static class CLIMain
    {
        private static string _playerName = string.Empty;
        private static string _uuid = string.Empty;
        private static List<string> _exportPaths = new();

        public static int Run(string[] args)
        {
            // 先加载语言（使用默认）
            try
            {
                if (!Core.Language.UsingLanguage.Equals("Default"))
                    Core.Language.Load(Core.Language.UsingLanguage);
            }
            catch
            {
                return ExitCodes.LanguageLoadFailed;
            }

            if (args.Length == 0)           // 交互式模式
                return RunInteractive();
            
            else                            // 非交互式模式
                return RunCommandLine(args);
            
        }

        private static int RunInteractive()
        {
            Console.WriteLine(Core.Language.Get("cli.welcome"));
            Console.WriteLine(Core.Language.Get("cli.help_hint"));
            Console.WriteLine();

            while (true)
            {
                Console.Write("> ");
                string? input = Console.ReadLine();
                if (string.Equals(input, "exit", StringComparison.OrdinalIgnoreCase))
                    break;
                if (string.Equals(input, "quit", StringComparison.OrdinalIgnoreCase))
                    break;
                if (string.IsNullOrWhiteSpace(input))
                    continue;

                string[] cmdArgs = input.SplitWithQuotes();
                if (cmdArgs.Length == 0) continue;

                HandleCommand(cmdArgs);
            }

            return ExitCodes.Success;
        }

        private static int RunCommandLine(string[] args)
        {
            _exportPaths.Clear();

            for (int i = 0; i < args.Length; i++)
            {
                string arg = args[i].ToLower();
                switch (arg)
                {
                    case "--player":
                    case "-p":
                        if (i + 1 >= args.Length)
                            return ExitCodes.MissingPlayerName;
                        _playerName = args[++i];
                        break;

                    case "--uuid":
                    case "-u":
                        if (string.IsNullOrEmpty(_playerName))
                        {
                            Console.WriteLine(Core.Language.Get("cli.error.no_player"));
                            return ExitCodes.MissingPlayerName;
                        }
                        if (!IsValidPlayerName(_playerName))
                        {
                            Console.WriteLine(Core.Language.Get("gui.error.invalid_player_name"));
                            return ExitCodes.InvalidPlayerName;
                        }
                        _uuid = Core.GenerateUUID.GenerateOfflineUUID(_playerName);
                        Console.WriteLine(_uuid);
                        break;

                    case "--export":
                    case "-e":
                        if (string.IsNullOrEmpty(_playerName) || string.IsNullOrEmpty(_uuid))
                        {
                            Console.WriteLine(Core.Language.Get("cli.error.need_uuid"));
                            return ExitCodes.MissingUUID;
                        }
                        // 收集所有导出路径
                        while (i + 1 < args.Length && !args[i + 1].StartsWith("--"))
                        {
                            if (!Directory.Exists(args[i + 1]))
                                args[i+1] = Path.Combine(Core.Variable.Seekfolder, args[i + 1]);
                            
                            _exportPaths.Add(args[++i]);
                        }
                        if (_exportPaths.Count == 0)
                        {
                            Console.WriteLine(Core.Language.Get("cli.error.no_export_path"));
                            return ExitCodes.InvalidArgument;
                        }
                        return ExportToServers();

                    case "--help":
                    case "-h":
                    case "/?":
                        PrintHelp();
                        return ExitCodes.Success;

                    case "--version":
                    case "-v":
                        Console.WriteLine($"BMOUG2 v{Information.Version}");
                        return ExitCodes.Success;

                    default:
                        Console.WriteLine(Core.Language.Get("cli.error.unknown_arg"), arg);
                        return ExitCodes.InvalidArgument;
                }
            }

            // 如果没有 --uuid 也没有 --export，但指定了 --player，默认只生成 UUID 不输出
            if (!string.IsNullOrEmpty(_playerName) && string.IsNullOrEmpty(_uuid))
            {
                if (!IsValidPlayerName(_playerName))
                {
                    Console.WriteLine(Core.Language.Get("gui.error.invalid_player_name"));
                    return ExitCodes.InvalidPlayerName;
                }
                _uuid = Core.GenerateUUID.GenerateOfflineUUID(_playerName);
                // 静默模式：只生成不输出，用于脚本内部使用
                // 如果有 --uuid 参数，上面已经输出了
            }

            return ExitCodes.Success;
        }

        private static int ExportToServers()
        {
            int successCount = 0;
            int failCount = 0;
            List<string> failedServers = new();

            foreach (string serverPath in _exportPaths)
            {
                string fullPath = Path.Combine(serverPath, "whitelist.json");
                if (!File.Exists(fullPath))
                {
                    Console.WriteLine(Core.Language.Get("cli.error.no_whitelist"), serverPath);
                    failedServers.Add(serverPath);
                    failCount++;
                    continue;
                }

                try
                {
                    Core.Write_to_whitelist.AddToWhitelist(fullPath, _playerName, _uuid);
                    Console.WriteLine(Core.Language.Get("cli.export_success"), serverPath);
                    successCount++;
                }
                catch (Exception ex)
                {
                    Console.WriteLine(Core.Language.Get("cli.export_failed"), serverPath, ex.Message);
                    Core.Variable.Log.Add($"CLI export failed: {ex.Message}", Log_Builder.Level.Error);
                    failedServers.Add(serverPath);
                    failCount++;
                }
            }

            Console.WriteLine();
            Console.WriteLine(Core.Language.Get("cli.export_summary"), successCount, _exportPaths.Count);

            if (failCount > 0)
            {
                Console.WriteLine(Core.Language.Get("cli.export_failed_list"));
                foreach (var server in failedServers)
                {
                    Console.WriteLine($"  - {server}");
                }
                return ExitCodes.WriteFailed;
            }

            return ExitCodes.Success;
        }

        private static bool IsValidPlayerName(string name)
        {
            return !string.IsNullOrWhiteSpace(name) &&
                   Regex.IsMatch(name, @"^[A-Za-z_][A-Za-z0-9_]+$");
        }



        private static void HandleCommand(string[] args)
        {
            string cmd = args[0].ToLower();
            switch (cmd)
            {
                case "generate":
                case "gen":
                    if (args.Length < 2)
                    {
                        Console.WriteLine(Core.Language.Get("cli.error.need_player"));
                        return;
                    }
                    _playerName = args[1];
                    _uuid = Core.GenerateUUID.GenerateOfflineUUID(_playerName);
                    Console.WriteLine(Core.Language.Get("cli.uuid_generated"), _playerName, _uuid);
                    break;

                case "export":
                    if (args.Length < 2)
                    {
                        Console.WriteLine(Core.Language.Get("cli.error.need_server"));
                        return;
                    }
                    if (string.IsNullOrEmpty(_uuid))
                    {
                        Console.WriteLine(Core.Language.Get("cli.error.gen_first"));
                        return;
                    }
                    for (int i = 1; i < args.Length; i++)
                    {
                        if (Directory.Exists(args[i]))
                            ExportToServer(args[i]);
                        else
                            ExportToServer(Path.Combine(Core.Variable.Seekfolder, args[i]));
                    }
                    break;

                case "list":
                    ListServers();
                    break;

                case "seekfolder":
                    if (args.Length < 2)
                    {
                        Console.WriteLine(Core.Variable.Seekfolder);
                        return;
                    }

                    string newpath = args[1];
                    // 验证路径是否存在
                    if (!Directory.Exists(newpath))
                    {
                        Console.WriteLine(Core.Language.Get("cli.error.invalid_path"));
                        return;
                    }

                    ListServers(newpath);
                    Console.Write(Core.Language.Get("cli.Confirm"));
                    string? response = Console.ReadLine();
                    if (response?.Equals("y", StringComparison.OrdinalIgnoreCase) == true)
                    {
                        Core.Variable.Seekfolder = newpath;
                        Console.WriteLine(Core.Language.Get("cli.seekfolder_updated"), newpath);
                    }
                    else
                        Console.WriteLine(Core.Language.Get("cli.seekfolder_cancelled"));
                    break;

                case "clear":
                    Console.Clear();
                    break;

                case "help":
                case "?":
                    PrintInteractiveHelp();
                    break;

                default:
                    Console.WriteLine(Core.Language.Get("cli.error.unknown_cmd"), cmd);
                    break;
            }
        }

        private static void ExportToServer(string serverPath)
        {
            string fullPath = Path.Combine(serverPath, "whitelist.json");
            if (!File.Exists(fullPath))
            {
                Console.WriteLine(Core.Language.Get("cli.error.no_whitelist"), serverPath);
                return;
            }

            try
            {
                Core.Write_to_whitelist.AddToWhitelist(fullPath, _playerName, _uuid);
                Console.WriteLine(Core.Language.Get("cli.export_success"), serverPath);
            }
            catch (Exception ex)
            {
                Console.WriteLine(Core.Language.Get("cli.export_failed"), serverPath, ex.Message);
                Core.Variable.Log.Add($"CLI export failed: {ex.Message}", Log_Builder.Level.Error);
            }
        }

        private static void ExportToServer(string[] args, ref int index)
        {
            // --export 后面跟服务器路径列表
            while (index + 1 < args.Length && !args[index + 1].StartsWith("--"))
            {
                ExportToServer(args[++index]);
            }
        }

        private static void ListServers(string? path = null)
        {
            string rootDir = path ?? Core.Variable.Seekfolder;
            if (!Directory.Exists(rootDir))
            {
                Console.WriteLine(Core.Language.Get("cli.error.invalid_path"));
                return;
            }

            int count = 0;
            Console.WriteLine(Core.Language.Get("cli.list_servers"));
            foreach (string dir in Directory.EnumerateDirectories(rootDir, "*", SearchOption.TopDirectoryOnly))
            {
                string whitelistPath = Path.Combine(dir, "whitelist.json");
                if (File.Exists(whitelistPath))
                {
                    string displayPath = Path.GetRelativePath(rootDir, dir);
                    Console.WriteLine($"  [{++count}] {displayPath}");
                }
            }

            if (count == 0)
            {
                Console.WriteLine(Core.Language.Get("cli.no_servers_found"));
            }
        }

        

        private static void PrintHelp()
        {
            Console.WriteLine(Core.Language.Get("entr.help.Usage"));
            Console.WriteLine(Core.Language.Get("entr.help.option"));
            Console.WriteLine($"  --player, -p <name>   {Core.Language.Get("cli.help.player")}");
            Console.WriteLine($"  --uuid, -u            {Core.Language.Get("cli.help.uuid")}");
            Console.WriteLine($"  --export, -e <path>   {Core.Language.Get("cli.help.export")}");
            Console.WriteLine($"  --help, -h, /?        {Core.Language.Get("entr.help.help")}");
        }

        private static void PrintInteractiveHelp()
        {
            Console.WriteLine(Core.Language.Get("cli.interactive_help"));
            Console.WriteLine("  generate / gen <name>  " + Core.Language.Get("cli.help.gen"));
            Console.WriteLine("  export <path>          " + Core.Language.Get("cli.help.export_cmd"));
            Console.WriteLine("  list                   " + Core.Language.Get("cli.help.list"));
            Console.WriteLine("  seekfolder <path>      " + Core.Language.Get("cli.help.seekfolder"));
            Console.WriteLine("  clear                  " + Core.Language.Get("cli.help.clear"));
            Console.WriteLine("  exit / quit            " + Core.Language.Get("cli.help.exit"));
            Console.WriteLine("  help / ?               " + Core.Language.Get("cli.help.help_cmd"));
        }
    }
}