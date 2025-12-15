using System;
using System.Collections.Generic;

namespace SpaceCourier
{
    public sealed class Graph
    {
        private readonly Dictionary<string, Planet> _planets =
            new(StringComparer.OrdinalIgnoreCase);

        public Planet AddPlanet(string name)
        {
            if (_planets.ContainsKey(name)) return _planets[name];
            var p = new Planet(name);
            _planets[name] = p;
            return p;
        }

        public Planet? Find(string name) =>
            _planets.TryGetValue(name, out var p) ? p : null;

        public IEnumerable<Planet> AllPlanets() => _planets.Values;

        public void Connect(string a, string b, int fuelCost, int risk)
        {
            var pa = AddPlanet(a);
            var pb = AddPlanet(b);
            pa.Connect(pb, fuelCost, risk);
        }
    }
}
