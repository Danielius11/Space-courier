namespace SpaceCourier
{
    public sealed class FuelLeakEvent : RandomEvent
    {
        private const int MinLoss = 5;
        private const int MaxLossExclusive = 21;

        public override RandomEventType Type => RandomEventType.FuelLeak;

        public override string Apply(Player player, Route route, Graph graph)
        {
            int loss = Rng.Next(MinLoss, MaxLossExclusive);
            player.SpendFuel(loss);
            return $"Fuel leak – lost {loss} fuel.";
        }
    }
}
