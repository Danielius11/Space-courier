using System;
using System.Linq;

namespace SpaceCourier
{
    public sealed class NavErrorEvent : RandomEvent
    {
        private const int FuelPenaltyDivisor = 5;

        public override RandomEventType Type => RandomEventType.NavError;

        public override string Apply(Player player, Route route, Graph graph)
        {
            var neighbors = route.To.Routes
                .Select(r => r.To)
                .Where(p => p != route.From)
                .ToList();

            if (neighbors.Count == 0)
            {
                return "Navigation error, but route unchanged (dead end).";
            }

            var detour = neighbors[Rng.Next(neighbors.Count)];
            player.MoveTo(detour);

            int penalty = Math.Max(1, route.FuelCost / FuelPenaltyDivisor);
            player.SpendFuel(penalty);

            return $"Navigation error – ended up on {detour.Name} (+{penalty} fuel penalty).";
        }
    }
}
