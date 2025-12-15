namespace SpaceCourier
{
    public abstract class RandomEvent
    {
        public abstract RandomEventType Type { get; }

        public abstract string Apply(Player player, Route route, Graph graph);
    }
}
