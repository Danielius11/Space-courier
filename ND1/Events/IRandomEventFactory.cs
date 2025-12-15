namespace SpaceCourier
{
    public interface IRandomEventFactory
    {
        RandomEvent Create(RandomEventType type);
    }
}
