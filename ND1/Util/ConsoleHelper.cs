using System;

namespace SpaceCourier
{
    public static class ConsoleHelper
    {
        public static bool AskYesNo(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                var s = (Console.ReadLine() ?? "").Trim().ToLowerInvariant();
                if (s is "y" or "yes") return true;
                if (s is "n" or "no") return false;
            }
        }

        public static int AskIntInRange(string prompt, int min, int max)
        {
            while (true)
            {
                Console.Write(prompt);
                var s = Console.ReadLine();
                if (int.TryParse(s, out var v) && v >= min && v <= max) return v;
            }
        }

        public static int AskRouteChoice(int routeCount)
        {
            while (true)
            {
                Console.Write("Pick a route (index) or 'x': ");
                var s = Console.ReadLine()?.Trim().ToLowerInvariant();
                if (string.IsNullOrWhiteSpace(s)) continue;
                if (s == "x") return -1;
                if (int.TryParse(s, out int idx) && idx >= 0 && idx < routeCount) return idx;
                Console.WriteLine("Invalid choice.");
            }
        }
    }
}
