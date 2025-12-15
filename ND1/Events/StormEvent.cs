using System;

namespace SpaceCourier
{
    public sealed class StormEvent : RandomEvent
    {
        private const int MinExtraPercent = 10;
        private const int MaxExtraPercentExclusive = 31;
        private const int HullPenaltyDivider = 2;

        public override RandomEventType Type => RandomEventType.Storm;

        public override string Apply(Player player, Route route, Graph graph)
        {
            int extraPct = Rng.Next(MinExtraPercent, MaxExtraPercentExclusive);
            if (player.Mod == ShipMod.ReinforcedHull)
            {
                extraPct /= HullPenaltyDivider;
            }

            int extraFuel = (int)Math.Ceiling(
                route.FuelCost * player.FuelMultiplier() * extraPct / 100.0);

            player.SpendFuel(extraFuel);
            return $"Space storm – extra fuel +{extraPct}% ({extraFuel}).";
        }
    }
}
