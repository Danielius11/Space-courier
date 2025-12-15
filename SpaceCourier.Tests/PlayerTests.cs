using NUnit.Framework;
using SpaceCourier;

namespace SpaceCourier.Tests
{
    [TestFixture]
    public class PlayerTests
    {
        [Test]
        public void SpendFuel_CannotGoBelowZero()
        {
            var earth = new Planet("Earth");
            var player = new Player(10, earth, false, ShipMod.None);

            player.SpendFuel(50);

            Assert.That(player.Fuel, Is.EqualTo(0));
        }

        [Test]
        public void AddFuel_IncreasesFuel()
        {
            var earth = new Planet("Earth");
            var player = new Player(10, earth, false, ShipMod.None);

            player.AddFuel(15);

            Assert.That(player.Fuel, Is.EqualTo(25));
        }

        [Test]
        public void FuelMultiplier_WithFuelRecycler_Is085()
        {
            var earth = new Planet("Earth");
            var player = new Player(10, earth, false, ShipMod.FuelRecycler);

            var m = player.FuelMultiplier();

            Assert.That(m, Is.EqualTo(0.85).Within(0.0001));
        }

        [Test]
        public void FuelMultiplier_WithNoMod_Is1()
        {
            var earth = new Planet("Earth");
            var player = new Player(10, earth, false, ShipMod.None);

            var m = player.FuelMultiplier();

            Assert.That(m, Is.EqualTo(1.0).Within(0.0001));
        }
    }
}
