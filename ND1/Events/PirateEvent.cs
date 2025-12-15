namespace SpaceCourier
{
    public sealed class PirateEvent : RandomEvent
    {
        private const double BaseLossChance = 0.60;
        private const double ShieldedHoldMultiplier = 0.5;

        public override RandomEventType Type => RandomEventType.Pirates;

        public override string Apply(Player player, Route route, Graph graph)
        {
            double lossChance = BaseLossChance;
            if (player.Mod == ShipMod.ShieldedHold)
            {
                lossChance *= ShieldedHoldMultiplier;
            }

            if (Rng.NextDouble() < lossChance)
            {
                player.LoseCargo();
            }

            return player.HasCargo
                ? "Pirates attacked, but the cargo is protected!"
                : "Pirates attacked and stole the cargo!";
        }
    }
}
