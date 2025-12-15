using System;

namespace SpaceCourier
{
    public sealed class Route
    {
        public Planet From { get; }
        public Planet To { get; }
        public int FuelCost { get; }
        public int Risk { get; }

        public Route(Planet from, Planet to, int fuelCost, int risk)
        {
            From = from;
            To = to;
            FuelCost = Math.Max(0, fuelCost);
            Risk = Math.Clamp(risk, 0, 100);
        }

        public override string ToString() => $"{From}->{To} | Fuel:{FuelCost} | Risk:{Risk}%";
    }
}
