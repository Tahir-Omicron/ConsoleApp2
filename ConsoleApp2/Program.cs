using System;
using System.IO;
using System.Collections.Generic;
using System.Text.Json;

namespace ConsoleApp2
{
    internal class Program
    {
        class Country
        {
            public string name { get; set; }
            public string code { get; set; }
            public string capital { get; set; }
            public string region { get; set; }
            public long population { get; set; }
            public string currency { get; set; }

            public override string ToString()
            {
                return $"Name: {name}\nCode: {code}\nCapital: {capital}\n" +
                       $"Region: {region}\nPopulation: {population}\nCurrency: {currency}\n";
            }
        }

        static void Main(string[] args)
        {
            var file = File.ReadAllText("countries.json");
            List<Country> list = JsonSerializer.Deserialize<List<Country>>(file);

            AddCountry(list, new Country()
            {
                name = "Azerbaijan",
                code = "AZ",
                capital = "Baku",
                region = "Asia",
                population = 10000000,
                currency = "AZN"
            });

            UpdateCountry(list, "Azerbaijan", 10100000);

            SearchCountry(list, "Azerbaijan");

            ShowAllCountries(list);

            DeleteCountry(list, "Azerbaijan");

            SaveCountries(list);
        }

        static void AddCountry(List<Country> list, Country country)
        {
            list.Add(country);
        }
        static void DeleteCountry(List<Country> list, string name)
        {
            foreach (var item in list)
            {
                if (item.name == name)
                {
                    list.Remove(item);
                    return;
                }
            }
        }

        static void UpdateCountry(List<Country> list, string name, long population)
        {
            foreach (var item in list)
            {
                if (item.name == name)
                {
                    item.population = population;
                    return;
                }
            }
        }

        static void SearchCountry(List<Country> list, string name)
        {
            foreach (var item in list)
            {
                if (item.name == name)
                {
                    Console.WriteLine(item);
                }
            }
        }

        static void ShowAllCountries(List<Country> list)
        {
            foreach (var item in list)
            {
                Console.WriteLine(item);
            }
        }

        static void SaveCountries(List<Country> list)
        {
            var json = JsonSerializer.Serialize(list,
                new JsonSerializerOptions { WriteIndented = true });

            File.WriteAllText("countries.json", json);
        }
    }
}