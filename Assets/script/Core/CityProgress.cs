using System;
using System.Collections.Generic;

namespace Morgen.Core
{
    public readonly struct City
    {
        public string Name { get; }
        public int Price { get; }

        public City(string name, int price)
        {
            Name = name;
            Price = price;
        }
    }

    public sealed class CityProgress
    {
        private readonly IReadOnlyList<City> cities;

        public int Balance { get; private set; }
        public int Purchased { get; private set; }
        public bool IsComplete => Purchased >= cities.Count;
        public City Next => cities[Purchased];
        public event Action Changed;

        public CityProgress(IReadOnlyList<City> cities, int balance, int purchased)
        {
            this.cities = cities;
            Balance = balance;
            Purchased = Math.Max(0, purchased);
        }

        public bool TryBuyNext()
        {
            if (IsComplete || Balance < Next.Price) return false;

            Balance -= Next.Price;
            Purchased++;
            Changed?.Invoke();
            return true;
        }
    }
}
