using NUnit.Framework;
using SpaceCourier;
using System.Linq;

namespace SpaceCourier.Tests
{
    [TestFixture]
    public class GraphTests
    {
        [Test]
        public void Connect_CreatesBidirectionalRoutes()
        {
            var graph = new Graph();

            graph.Connect("Earth", "Luna", 8, 15);

            var earth = graph.Find("Earth")!;
            var luna = graph.Find("Luna")!;

            var earthRoutes = earth.Routes.ToList();
            var lunaRoutes = luna.Routes.ToList();

            Assert.That(earthRoutes.Count, Is.EqualTo(1));
            Assert.That(lunaRoutes.Count, Is.EqualTo(1));
            Assert.That(earthRoutes[0].To, Is.EqualTo(luna));
            Assert.That(lunaRoutes[0].To, Is.EqualTo(earth));
        }
    }
}
