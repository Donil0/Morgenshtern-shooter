using System;
using System.Collections.Generic;

namespace Morgen.Core
{
    public static class CityCatalog
    {
        // Save files contain the number purchased, so append new entries in order.
        public static IReadOnlyList<City> All { get; } = Array.AsReadOnly(new[]
        {
            new City("Самара", 50),
            new City("Урюпинск", 50),
            new City("Пермь", 60),
            new City("Тольятти", 60),
            new City("Петрозаводск", 70),
            new City("Уфа", 70),
            new City("Омск", 80),
            new City("Оренбург", 80),
            new City("Пенза", 90),
            new City("Сыктывкар", 100)
        });
    }
}
