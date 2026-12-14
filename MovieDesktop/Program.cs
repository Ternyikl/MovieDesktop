using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Text;

namespace MovieDesktop
{
    internal class Program
    {
        [DllImport("kernel32.dll")]
        private static extern bool AttachConsole(int processId);

        [DllImport("kernel32.dll")]
        private static extern bool AllocConsole();

        private const int ATTACH_PARENT_PROCESS = -1;

        [STAThread]
        public static int Main(string[] args)
        {
            if (args.Length > 0 && args[0] == "--cli")
            {
                // Use the console we were launched from, or open a new one
                if (!AttachConsole(ATTACH_PARENT_PROCESS))
                {
                    AllocConsole();

                    Console.WriteLine("Running in console mode!\n\n");
                    // ... your console logic here ...
                    return RunConsole();
                }
            }

            // Normal WPF startup
            var app = new App();
            app.InitializeComponent();
            return app.Run();
        }

        private static int RunConsole()
        {
            var statisztika = new Statisztika(true);
            List<Movie> movies = statisztika.ImportData();

            Console.WriteLine($"A filmek átlagos értékelése: {statisztika.MoviesAvgRating(movies)}");
            Console.WriteLine(statisztika.MovieWithHighestRating(movies).ToString());
            Console.WriteLine($"2000 után készült filmek száma: {statisztika.MoviesAfter2000(movies)}");

            statisztika.SelectedYear(movies);
            return 0;
        }
    }
}
