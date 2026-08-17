//boyuan5629-s-Minecraft-offline-UUID-generator v2.0.0-beta

using BMOUG2.Core;
using BMOUG2.GUI;
using static BMOUG2.Core.Language;
using static BMOUG2.Core.Variable;
using static BMOUG2.Core.Information;
using static BMOUG2.Core.Toolset;
using Boyuan5629_codebase.Base;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace BMOUG2._Entrance
{
    internal static partial class Program
    {
        public static readonly string[] ValidParams = 
            [
            "--lang",
            "-h",
            "--help",
            "/?",
            "-v",
            "--version",
            "--GUI",
            "--TUI",
            "--CLI",
            "--seekfolder",
            "--seek",
            "--DisableRootDirectoryWarning"
            ];

        [DllImport("kernel32.dll")] static extern bool AttachConsole(int dwProcessId);
        [DllImport("kernel32.dll")] static extern bool AllocConsole();
        [DllImport("kernel32.dll")] static extern bool FreeConsole();
        [DllImport("user32.dll", EntryPoint = "MessageBoxW", CharSet = CharSet.Unicode)]
        static extern int MessageBox(IntPtr hWnd, string text, string caption, uint type);

        public static bool AttachOrAlloc()
        {
            if (AttachConsole(-1))
                return true;
            else
                return AllocConsole();
        }

        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main(string[] args)
        {
            // 参数解析
            if (args.Contains("--lang"))
            {
                int langIndex = Array.IndexOf(args, "--lang");
                if (langIndex + 1 < args.Length)
                {
                    string langValue = args[langIndex + 1];
                    Load(langValue);
                }
                else
                {
                    Log.Add("Missing value for --lang option.", Boyuan5629_codebase.Base.Log_Builder.Level.Error);
                    Log.Dispose();
                    return;
                }
            }
            else
                Load(); // Load default language if no --lang argument is provided

            if (args.Contains("-v"))
            {
                AttachOrAlloc();
                Console.WriteLine($"{name_s} v{Information.Version}");
                Console.WriteLine(Get("pause"));
                _ = Console.ReadKey();
                Pause();
                FreeConsole();
                Log.Dispose();
                return;
            }
            if (args.Contains("--version"))
            {
                AttachOrAlloc();
                Console.WriteLine($"{name_l}\nVersion:{Information.Version}");
                Console.WriteLine(Get("pause"));
                _ = Console.ReadKey();
                Pause();
                FreeConsole();
                Log.Dispose();
                return;
            }

            if(args.Contains("-h") || args.Contains("--help") || args.Contains("/?"))
            {
                AttachOrAlloc();
                if (args.Length == 1)
                {
                    Console.WriteLine("Usage: BMOUG2 [options]");
                    Console.WriteLine("Options:");
                    Console.WriteLine($"  -h, --help, /?        {Get("entr.help.help")}");
                    Console.WriteLine($"  -v                    {Get("entr.help.v")}");
                    Console.WriteLine($"  --version             {Get("entr.help.version")}");
                    Console.WriteLine($"  --GUI                 {Get("entr.help.gui")}");
                    Console.WriteLine($"  --TUI                 {Get("entr.help.tui")}");
                    Console.WriteLine($"  --CLI                 {Get("entr.help.cli")}");
                    Console.WriteLine($"  --seekfolder          {Get("entr.help.seekfolder")}");
                    Console.WriteLine($"  --seek                {Get("entr.help.seek")}");
                    Console.WriteLine($"  --lang                {Get("entr.help.lang")}");
                }
                else
                {
                    if (args.Contains("--seekfolder"))
                    {
                        Console.WriteLine("Usage: BMOUG2 --seekfolder <folder_path>");
                    }
                    if (args.Contains("--seek"))
                    {
                        Console.WriteLine("Usage: BMOUG2 --seek <folder_path>");
                    }
                    if (args.Contains("--GUI"))
                    {
                        Console.WriteLine("Usage: BMOUG2 --GUI");
                    }
                    if (args.Contains("--TUI"))
                    {
                        Console.WriteLine("Usage: BMOUG2 --TUI");
                    }
                    if (args.Contains("--CLI"))
                    {
                        Console.WriteLine("Usage: BMOUG2 --CLI");
                    }
                    if (args.Contains("--lang"))
                    {
                        Console.WriteLine("Usage: BMOUG2 --lang <language_code>");
                    }
                }
                Pause();
                FreeConsole();
                Log.Dispose();
                return;
            }

            if (args.Contains("--seekfolder"))
            {
                int idx = Array.IndexOf(args, "--seekfolder");
                if (idx + 1 < args.Length)
                {
                    if (Path.Exists(args[idx + 1]))
                        Seekfolder = args[idx + 1];
                    else
                    {
                        Log.Add($"The specified seek folder '{args[idx + 1]}' does not exist.", Log_Builder.Level.Error);
                        Log.Dispose();
                        return;
                    }
                }
                else 
                {
                    Log.Add("Missing value for --seekfolder option.", Log_Builder.Level.Error);
                    Log.Dispose();
                    return;
                }
            }
            if (args.Contains("--seek"))
            {
                int idx = Array.IndexOf(args, "--seek");
                if (idx + 1 < args.Length)
                {
                    if (Path.Exists(args[idx + 1]))
                        Seekfolder = args[idx + 1];
                    else
                    {
                        Log.Add($"The specified seek folder '{args[idx + 1]}' does not exist.", Log_Builder.Level.Error);
                        Log.Dispose();
                        return;
                    }
                }
                else 
                {
                    Log.Add("Missing value for --seek option.", Log_Builder.Level.Error);
                    Log.Dispose();
                    return;
                }
            }


            /* 获取当前程序所在的目录路径 */
            string exeDir = AppDomain.CurrentDomain.BaseDirectory;
            /* 获取该路径的根目录部分 (例如 "C:\") */
            string? rootPath = Path.GetPathRoot(exeDir);
            if ((!args.Contains("--DisableRootDirectoryWarning")) && (Seekfolder.StartsWith(@"..\") &&
                string.Equals(exeDir, rootPath, StringComparison.OrdinalIgnoreCase)))
            {
                int result = MessageBox(IntPtr.Zero, "Installing the program to the root directory might cause recursive issues. Do you want to continue?", name_s, 3 | 48);
                switch (result)
                {
                    case 6:  // IDYES = 6
                        break;
                    case 7:  // IDNO = 7
                        Log.Dispose();
                        return;
                }
            }

            if (args.Contains("--CLI"))
            {
                int idx = Array.IndexOf(args, "--CLI");
                string[] CLIargs = args[(idx + 1)..]; // 获取 --CLI 后的所有参数
                AttachOrAlloc();
                CLI.CLIMain.Run(CLIargs);
                FreeConsole();
            }
            else if (args.Contains("--TUI"))
            {
                AttachOrAlloc();
                TUI.TUIMain.Run();
                FreeConsole();
            }
            else// GUI
            {
                // To customize application configuration such as set high DPI settings or default font,
                // see https://aka.ms/applicationconfiguration.
                ApplicationConfiguration.Initialize();
                Application.Run(new MainW());
            }

            Log.Dispose();
        }
    }
}