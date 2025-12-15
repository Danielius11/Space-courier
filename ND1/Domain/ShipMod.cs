namespace SpaceCourier
{
    public enum ShipMod
    {
        None = 0,
        FuelRecycler = 1,    // -15% fuel cost
        ShieldedHold = 2,    // halves pirate cargo loss chance
        NavComputer = 3,     // -40% chance to NavError
        ReinforcedHull = 4   // halves storm penalty
    }
}
