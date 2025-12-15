using System;

namespace SpaceCourier
{
    public sealed class RandomEventFactory : IRandomEventFactory
    {
        public RandomEvent Create(RandomEventType type) =>
            type switch
            {
                RandomEventType.Pirates => new PirateEvent(),
                RandomEventType.Storm => new StormEvent(),
                RandomEventType.FuelLeak => new FuelLeakEvent(),
                RandomEventType.NavError => new NavErrorEvent(),
                _ => throw new ArgumentOutOfRangeException(nameof(type), type, "Unknown event type.")
            };
    }
}
