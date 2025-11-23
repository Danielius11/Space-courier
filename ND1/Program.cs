// File: SpaceCourier/Program.cs
// .NET 6+ console app

using System;
using System.Collections.Generic;
using System.Linq;

namespace SpaceCourier
{
    // Single-choice enum: no [Flags], no bit masks
    public enum ShipMod
    {
        None = 0,
        FuelRecycler = 1,    // -15% fuel cost
        ShieldedHold = 2,    // halves pirate cargo loss chance
        NavComputer = 3,     // -40% chance to NavError
        ReinforcedHull = 4   // halves storm penalty
    }

    public sealed class Planet
    {
        public string Name { get; }
        private readonly List<Route> _routes = new();

        public Planet(string name) => Name = name;
        public IEnumerable<Route> Routes => _routes;

        public void Connect(Planet other, int fuelCost, int risk)
        {
            var a = new Route(this, other, fuelCost, risk);
            var b = new Route(other, this, fuelCost, risk);
            _routes.Add(a);
            other._routes.Add(b);
        }

        public override string ToString() => Name;
    }

    public sealed class Route
    {
        public Planet From { get; }
        public Planet To { get; }
        public int FuelCost { get; }     // base cost
        public int Risk { get; }         // 0..100

        public Route(Planet from, Planet to, int fuelCost, int risk)
        {
            From = from;
            To = to;
            FuelCost = Math.Max(0, fuelCost);
            Risk = Math.Clamp(risk, 0, 100);
        }

        public override string ToString() => $"{From}->{To} | Fuel:{FuelCost} | Risk:{Risk}%";
    }

    public sealed class Graph
    {
        private readonly Dictionary<string, Planet> _planets = new(StringComparer.OrdinalIgnoreCase);

        public Planet AddPlanet(string name)
        {
            if (_planets.ContainsKey(name)) return _planets[name];
            var p = new Planet(name);
            _planets[name] = p;
            return p;
        }

        public Planet? Find(string name) => _planets.TryGetValue(name, out var p) ? p : null;
        public IEnumerable<Planet> AllPlanets() => _planets.Values;

        public void Connect(string a, string b, int fuelCost, int risk)
        {
            var pa = AddPlanet(a);
            var pb = AddPlanet(b);
            pa.Connect(pb, fuelCost, risk);
        }
    }

    public sealed class Player
    {
        public int Fuel { get; private set; }
        public bool HasCargo { get; private set; } = true;
        public bool HasInsurance { get; private set; }
        public ShipMod Mod { get; private set; } = ShipMod.None;
        public Planet Current { get; private set; }

        public Player(int fuel, Planet start, bool insurance, ShipMod mod)
        {
            Fuel = Math.Max(0, fuel);
            Current = start;
            HasInsurance = insurance;
            Mod = mod;
        }

        public double FuelMultiplier()
        {
            double m = 1.0;
            if (Mod == ShipMod.FuelRecycler) m *= 0.85; // why: balance
            return m;
        }

        public void SpendFuel(int amount) => Fuel = Math.Max(0, Fuel - Math.Max(0, amount));
        public void AddFuel(int amount) => Fuel += Math.Max(0, amount);

        public void LoseCargo()
        {
            if (HasInsurance && Rng.NextDouble() < 0.5) return; // why: insurance salvage
            HasCargo = false;
        }

        public void MoveTo(Planet p) => Current = p;
    }

    public enum RandomEventType { None, Pirates, Storm, FuelLeak, NavError }

    public sealed class RandomEventEngine
    {
        private readonly (RandomEventType type, int weight)[] _weights = new[]
        {
            (RandomEventType.Pirates, 35),
            (RandomEventType.Storm, 30),
            (RandomEventType.FuelLeak, 20),
            (RandomEventType.NavError, 15)
        };

        public RandomEventType RollEventType(ShipMod mod)
        {
            int total = 0;
            var adjusted = new List<(RandomEventType type, int weight)>();
            foreach (var (type, weight) in _weights)
            {
                var w = weight;
                if (type == RandomEventType.NavError && mod == ShipMod.NavComputer)
                    w = (int)Math.Round(w * 0.6);
                adjusted.Add((type, Math.Max(1, w)));
                total += Math.Max(1, w);
            }

            int roll = Rng.Next(1, total + 1);
            foreach (var (type, weight) in adjusted)
            {
                roll -= weight;
                if (roll <= 0) return type;
            }
            return RandomEventType.Pirates;
        }

        public bool Triggered(int routeRisk) => Rng.Next(0, 100) < Math.Clamp(routeRisk, 0, 100);

        public string ApplyEvent(RandomEventType type, Player player, Route route, Graph graph)
        {
            switch (type)
            {
                case RandomEventType.Pirates:
                    {
                        double lossChance = 0.60;
                        if (player.Mod == ShipMod.ShieldedHold) lossChance *= 0.5;
                        if (Rng.NextDouble() < lossChance) player.LoseCargo();
                        return player.HasCargo
                            ? "Pirates attacked, but the cargo is protected!"
                            : "Pirates attacked and stole the cargo!";
                    }
                case RandomEventType.Storm:
                    {
                        int extraPct = Rng.Next(10, 31);
                        if (player.Mod == ShipMod.ReinforcedHull) extraPct /= 2;
                        int extraFuel = (int)Math.Ceiling(route.FuelCost * player.FuelMultiplier() * extraPct / 100.0);
                        player.SpendFuel(extraFuel);
                        return $"Space storm – extra fuel +{extraPct}% ({extraFuel}).";
                    }
                case RandomEventType.FuelLeak:
                    {
                        int loss = Rng.Next(5, 21);
                        player.SpendFuel(loss);
                        return $"Fuel leak – lost {loss} fuel.";
                    }
                case RandomEventType.NavError:
                    {
                        var neighbors = route.To.Routes.Select(r => r.To).Where(p => p != route.From).ToList();
                        if (neighbors.Count == 0)
                            return "Navigation error, but route unchanged (dead end).";
                        var detour = neighbors[Rng.Next(neighbors.Count)];
                        player.MoveTo(detour);
                        int penalty = Math.Max(1, route.FuelCost / 5);
                        player.SpendFuel(penalty);
                        return $"Navigation error – ended up on {detour.Name} (+{penalty} fuel penalty).";
                    }
                default:
                    return "Nothing happened.";
            }
        }
    }

    public static class Rng
    {
        private static Random _rand = new Random();
        public static void Reseed(int seed) => _rand = new Random(seed);
        public static int Next(int min, int max) => _rand.Next(min, max);
        public static int Next(int max) => _rand.Next(max);
        public static double NextDouble() => _rand.NextDouble();
    }

    public sealed class Game
    {
        private readonly Graph _graph = new();
        private readonly RandomEventEngine _events = new();

        private Player _player = null!;
        private Planet _start = null!;
        private Planet _goal = null!;
        private bool _quit;

        public void Run()
        {
            Title();
            SetupRng();
            BuildMap();
            SetupGame();
            Loop();
            Goodbye();
        }

        private void Title()
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.WriteLine("=== SPACE COURIER ===");
            Console.WriteLine("Goal: deliver the cargo to the destination planet without running out of fuel or losing the cargo.");
            Console.WriteLine();
        }

        private void SetupRng()
        {
            Console.Write("Optionally enter an RNG seed (press Enter for random): ");
            var s = Console.ReadLine();
            if (int.TryParse(s, out var seed)) Rng.Reseed(seed);
        }

        private void BuildMap()
        {
            _graph.Connect("Earth", "Luna", 8, 15);
            _graph.Connect("Luna", "Mars", 14, 25);
            _graph.Connect("Earth", "Venus", 10, 20);
            _graph.Connect("Venus", "Mercury", 12, 30);
            _graph.Connect("Mars", "Ceres", 9, 20);
            _graph.Connect("Ceres", "Jupiter", 18, 35);
            _graph.Connect("Mars", "Phobos", 4, 10);
            _graph.Connect("Phobos", "Deimos", 5, 15);
            _graph.Connect("Deimos", "Jupiter", 16, 30);
            _graph.Connect("Jupiter", "Europa", 7, 15);
            _graph.Connect("Europa", "Ganymede", 9, 20);
            _graph.Connect("Ganymede", "Zenith", 14, 25);
            _graph.Connect("Ceres", "Europa", 11, 22);
        }

        private void SetupGame()
        {
            _start = _graph.Find("Earth")!;
            _goal = _graph.Find("Zenith")!;
            int baseFuel = 80;

            Console.WriteLine($"Start: {_start.Name}, Destination: {_goal.Name}, Starting fuel: {baseFuel}");
            bool insurance = AskYesNo("Buy cargo insurance? (50% chance to keep cargo if lost) [y/n]: ");
            if (insurance)
            {
                baseFuel -= 5;
                Console.WriteLine("Insurance enabled (-5 fuel).");
            }

            Console.WriteLine("Choose ONE ship modification:");
            Console.WriteLine("  1) Fuel Recycler (−15% fuel cost)");
            Console.WriteLine("  2) Shielded Hold (lower pirate cargo loss)");
            Console.WriteLine("  3) Nav Computer (lower navigation error chance)");
            Console.WriteLine("  4) Reinforced Hull (lower storm penalty)");
            Console.WriteLine("  0) No modifications");
            int modSel = AskIntInRange("Your choice: ", 0, 4);

            ShipMod mod = ShipMod.None;
            switch (modSel)
            {
                case 1: mod = ShipMod.FuelRecycler; break;
                case 2: mod = ShipMod.ShieldedHold; break;
                case 3: mod = ShipMod.NavComputer; break;
                case 4: mod = ShipMod.ReinforcedHull; break;
            }

            _player = new Player(baseFuel, _start, insurance, mod);
            Console.WriteLine();
        }

        private void Loop()
        {
            while (!_quit)
            {
                Console.Clear(); // refresh screen every turn
                PrintStatus();

                if (_player.Current == _goal && _player.HasCargo)
                {
                    Console.WriteLine("🎉 Victory! The cargo has been delivered to the destination planet.");
                    return;
                }

                var routes = _player.Current.Routes.ToList();
                if (routes.Count == 0)
                {
                    Console.WriteLine("Dead end. No routes available. Defeat.");
                    return;
                }

                for (int i = 0; i < routes.Count; i++)
                {
                    var r = routes[i];
                    int displayedCost = (int)Math.Ceiling(r.FuelCost * _player.FuelMultiplier());
                    Console.WriteLine($" [{i}] {r.To.Name} | Fuel: {displayedCost} | Risk: {r.Risk}%");
                }
                Console.WriteLine(" [x] Exit");

                int choice = AskRouteChoice(routes.Count);
                if (choice == -1) { _quit = true; break; }

                var route = routes[choice];

                int fuelToSpend = (int)Math.Ceiling(route.FuelCost * _player.FuelMultiplier());
                _player.SpendFuel(fuelToSpend);
                var destination = route.To;

                if (_player.Fuel <= 0)
                {
                    Console.WriteLine($"Fuel depleted after travel ({fuelToSpend}). Defeat.");
                    return;
                }

                string eventMsg = "No events.";
                if (_events.Triggered(route.Risk))
                {
                    var type = _events.RollEventType(_player.Mod);
                    eventMsg = _events.ApplyEvent(type, _player, route, _graph);
                }

                if (_player.Current == route.From)
                {
                    _player.MoveTo(destination);
                }

                Console.WriteLine($"⚠ {eventMsg}");
                Console.Write("Press Enter to continue...");
                Console.ReadLine();

                if (!_player.HasCargo)
                {
                    Console.WriteLine("❌ Cargo lost. Defeat.");
                    return;
                }

                if (_player.Fuel <= 0)
                {
                    Console.WriteLine("❌ Not enough fuel to continue. Defeat.");
                    return;
                }

                Console.WriteLine();
            }
        }

        private void PrintStatus()
        {
            Console.WriteLine("----------------------------------------");
            Console.WriteLine($"Location: {_player.Current.Name} | Destination: {_goal.Name}");
            Console.WriteLine($"Fuel: {_player.Fuel} | Cargo: {(_player.HasCargo ? "Yes" : "No")}");
            Console.WriteLine($"Insurance: {(_player.HasInsurance ? "Yes" : "No")} | Mod: {(_player.Mod == ShipMod.None ? "None" : _player.Mod.ToString())}");
            Console.WriteLine("----------------------------------------");
        }

        private void Goodbye()
        {
            Console.WriteLine();
            Console.WriteLine("Thanks for playing! Press Enter to close.");
            Console.ReadLine();
        }

        private static bool AskYesNo(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                var s = (Console.ReadLine() ?? "").Trim().ToLowerInvariant();
                if (s is "y" or "yes") return true;
                if (s is "n" or "no") return false;
            }
        }

        private static int AskIntInRange(string prompt, int min, int max)
        {
            while (true)
            {
                Console.Write(prompt);
                var s = Console.ReadLine();
                if (int.TryParse(s, out var v) && v >= min && v <= max) return v;
            }
        }

        private static int AskRouteChoice(int routeCount)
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

    public static class Program
    {
        public static void Main()
        {
            new Game().Run();
        }
    }
}
