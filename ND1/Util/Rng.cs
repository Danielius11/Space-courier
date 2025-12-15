using System;

namespace SpaceCourier
{
    public static class Rng
    {
        private static Random _rand = new Random();

        public static void Reseed(int seed) => _rand = new Random(seed);

        public static int Next(int min, int max) => _rand.Next(min, max);

        public static int Next(int max) => _rand.Next(max);

        public static double NextDouble() => _rand.NextDouble();
    }
}
