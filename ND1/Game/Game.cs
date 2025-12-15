using System;
using System.Collections.Generic;
using System.Linq;

namespace SpaceCourier
{
    public sealed class Game
    {
        private const int BaseFuel = 80;
        private const int InsuranceFuelPenalty = 5;

        private readonly Graph _graph = new();
        private readonly RandomEventEngine _events;

        private Player _player = null!;
        private Planet _start = null!;
        private Planet _goal = null!;
        private bool _quit;

        public Game()
        {
            _events = new RandomEventEngine(new RandomEventFactory());
        }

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
            int fuel = BaseFuel;

            Console.WriteLine($"Start: {_start.Name}, Destination: {_goal.Name}, Starting fuel: {fuel}");
            bool insurance = ConsoleHelper.AskYesNo("Buy cargo insurance? (50% chance to keep cargo if lost) [y/n]: ");
            if (insurance)
            {
                fuel -= InsuranceFuelPenalty;
                Console.WriteLine($"Insurance enabled (-{InsuranceFuelPenalty} fuel).");
            }
            Console.WriteLine("Choose ONE ship modification:");
            Console.WriteLine("  1) Fuel Recycler (−15% fuel cost)");
            Console.WriteLine("  2) Shielded Hold (lower pirate cargo loss)");
            Console.WriteLine("  3) Nav Computer (lower navigation error chance)");
            Console.WriteLine("  4) Reinforced Hull (lower storm penalty)");
            Console.WriteLine("  0) No modifications");
            int modSel = ConsoleHelper.AskIntInRange("Your choice: ", 0, 4);
            ShipMod mod = ShipMod.None;
            switch (modSel)
            {
                case 1: mod = ShipMod.FuelRecycler; break;
                case 2: mod = ShipMod.ShieldedHold; break;
                case 3: mod = ShipMod.NavComputer; break;
                case 4: mod = ShipMod.ReinforcedHull; break;
            }
            _player = new Player(fuel, _start, insurance, mod);
            Console.WriteLine();
        }

        private void Loop()
        {
            while (!_quit)
            {
                Console.Clear();
                PrintStatus();
                if (CheckVictory()) return;
                var routes = _player.Current.Routes.ToList();
                if (CheckDeadEnd(routes)) return;
                PrintRoutes(routes);
                Console.WriteLine(" [x] Exit");

                int choice = ConsoleHelper.AskRouteChoice(routes.Count);
                if (choice == -1)
                {
                    _quit = true;
                    break;
                }
                HandleRouteSelection(routes[choice]);
                if (CheckDefeat()) return;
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
        private bool CheckVictory()
        {
            if (_player.Current == _goal && _player.HasCargo)
            {
                Console.WriteLine("🎉 Victory! The cargo has been delivered to the destination planet.");
                return true;
            }
            return false;
        }
        private static bool CheckDeadEnd(List<Route> routes)
        {
            if (routes.Count == 0)
            {
                Console.WriteLine("Dead end. No routes available. Defeat.");
                return true;
            }
            return false;
        }
        private void PrintRoutes(List<Route> routes)
        {
            for (int i = 0; i < routes.Count; i++)
            {
                var r = routes[i];
                int displayedCost = (int)Math.Ceiling(r.FuelCost * _player.FuelMultiplier());
                Console.WriteLine($" [{i}] {r.To.Name} | Fuel: {displayedCost} | Risk: {r.Risk}%");
            }
        }
        private void HandleRouteSelection(Route route)
        {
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
                eventMsg = _events.ApplyRandomEvent(_player, route, _graph);
            }

            if (_player.Current == route.From)
            {
                _player.MoveTo(destination);
            }
            Console.WriteLine($"⚠ {eventMsg}");
            Console.Write("Press Enter to continue...");
            Console.ReadLine();
        }
        private bool CheckDefeat()
        {
            if (!_player.HasCargo)
            {
                Console.WriteLine("❌ Cargo lost. Defeat.");
                return true;
            }

            if (_player.Fuel <= 0)
            {
                Console.WriteLine("❌ Not enough fuel to continue. Defeat.");
                return true;
            }

            return false;
        }
        private void Goodbye()
        {
            Console.WriteLine();
            Console.WriteLine("Thanks for playing! Press Enter to close.");
            Console.ReadLine();
        }
    }
}
