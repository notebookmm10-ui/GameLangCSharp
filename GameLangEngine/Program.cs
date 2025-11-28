using System;
using System.IO;
using System.Windows.Forms;

namespace GameLangEngine
{
    static class Program
    {
        [STAThread]
        static void Main(string[] args)
        {
            if (args.Length == 0)
            {
                Console.WriteLine("Usage: GameLangEngine.exe examples\\example.gsx");
                return;
            }

            string scriptPath = args[0];
            if (!File.Exists(scriptPath))
            {
                Console.WriteLine("Script not found: " + scriptPath);
                return;
            }

            var text = File.ReadAllText(scriptPath);
            var parser = new GSParser(text, scriptPath);
            var program = parser.Parse();

            Application.SetHighDpiMode(HighDpiMode.SystemAware);
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            using (var engine = new Engine(program))
            {
                Application.Run(engine.Form);
            }
        }
    }
}
