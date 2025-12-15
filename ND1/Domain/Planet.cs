using System.Collections.Generic;

namespace SpaceCourier
{
    public sealed class Planet
    {
        public string Name { get; }

        private readonly List<Route> _routes = new();

        public Planet(string name)
        {
            Name = name;
        }

        public IEnumerable<Route> Routes => _routes;

        public void Connect(Planet other, int fuelCost, int risk)
        {
            var a = new Route(this, other, fuelCost, risk);
            var b = new Route(other, this, fuelCost, risk);
            _routes.Add(a);
            other._routes.Add(b);
        }

        public override string ToString() => Name;
    }
}
