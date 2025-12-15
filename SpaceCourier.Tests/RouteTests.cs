using NUnit.Framework;
using SpaceCourier;

namespace SpaceCourier.Tests
{
    [TestFixture]
    public class RouteTests
    {
        [Test]
        public void Route_RiskIsClampedBetween0And100()
        {
            var earth = new Planet("Earth");
            var luna = new Planet("Luna");

            var routeLow = new Route(earth, luna, 10, -50);
            var routeHigh = new Route(earth, luna, 10, 150);

            Assert.That(routeLow.Risk, Is.EqualTo(0));
            Assert.That(routeHigh.Risk, Is.EqualTo(100));
        }

        [Test]
        public void Route_FuelCostIsNotNegative()
        {
            var earth = new Planet("Earth");
            var luna = new Planet("Luna");

            var route = new Route(earth, luna, -10, 10);

            Assert.That(route.FuelCost, Is.EqualTo(0));
        }
    }
}
