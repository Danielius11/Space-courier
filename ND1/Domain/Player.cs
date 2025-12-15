using System;

namespace SpaceCourier
{
    public sealed class Player
    {
        public int Fuel { get; private set; }
        public bool HasCargo { get; private set; } = true;
        public bool HasInsurance { get; private set; }
        public ShipMod Mod { get; private set; } = ShipMod.None;
        public Planet Current { get; private set; }

        public Player(int fuel, Planet start, bool insurance, ShipMod mod)
        {
            Fuel = Math.Max(0, fuel);
            Current = start;
            HasInsurance = insurance;
            Mod = mod;
        }

        public double FuelMultiplier()
        {
            double m = 1.0;
            if (Mod == ShipMod.FuelRecycler) m *= 0.85;
            return m;
        }

        public void SpendFuel(int amount)
        {
            var a = Math.Max(0, amount);
            Fuel = Math.Max(0, Fuel - a);
        }

        public void AddFuel(int amount)
        {
            var a = Math.Max(0, amount);
            Fuel += a;
        }

        public void LoseCargo()
        {
            // Insurance gives 50% chance to keep cargo even when event says it's lost
            if (HasInsurance && Rng.NextDouble() < 0.5) return;
            HasCargo = false;
        }

        public void MoveTo(Planet p) => Current = p;
    }
}
