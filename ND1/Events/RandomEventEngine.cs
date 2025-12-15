using System;
using System.Collections.Generic;

namespace SpaceCourier
{
    public sealed class RandomEventEngine
    {
        private const int MaxRiskPercent = 100;
        private const double NavComputerRiskMultiplier = 0.6;

        private readonly (RandomEventType type, int weight)[] _weights =
        {
            (RandomEventType.Pirates, 35),
            (RandomEventType.Storm, 30),
            (RandomEventType.FuelLeak, 20),
            (RandomEventType.NavError, 15)
        };

        private readonly IRandomEventFactory _factory;

        public RandomEventEngine(IRandomEventFactory factory)
        {
            _factory = factory;
        }

        public RandomEventType RollEventType(ShipMod mod)
        {
            int total = 0;
            var adjusted = new List<(RandomEventType type, int weight)>();

            foreach (var (type, weight) in _weights)
            {
                int w = weight;
                if (type == RandomEventType.NavError && mod == ShipMod.NavComputer)
                {
                    w = (int)Math.Round(w * NavComputerRiskMultiplier);
                }

                w = Math.Max(1, w);
                adjusted.Add((type, w));
                total += w;
            }

            int roll = Rng.Next(1, total + 1);

            foreach (var (type, weight) in adjusted)
            {
                roll -= weight;
                if (roll <= 0) return type;
            }

            return RandomEventType.Pirates;
        }

        public bool Triggered(int routeRisk)
        {
            int clamped = Math.Clamp(routeRisk, 0, MaxRiskPercent);
            return Rng.Next(0, MaxRiskPercent) < clamped;
        }

        public string ApplyRandomEvent(Player player, Route route, Graph graph)
        {
            var type = RollEventType(player.Mod);
            var evt = _factory.Create(type);
            return evt.Apply(player, route, graph);
        }
    }
}
