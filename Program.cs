using System;
using System.Collections.Generic;
using System.Linq;

namespace Lesson_of_world
{
    class Client
    {
        public int Id { get; set; }
        public string Name { get; set; }
    }

    class Order
    {
        public int Id { get; set; }
        public int ClientId { get; set; }
        public DateTime Date { get; set; }
        public decimal Amount { get; set; }
    }

    class Program
    {
        static void Main(string[] args)
        {
            var clients = new List<Client>
            {
                new Client { Id = 1, Name = "Alice" },
                new Client { Id = 2, Name = "Bob" },
                new Client { Id = 3, Name = "Charlie" }
            };

            var orders = new List<Order>
            {
                new Order { Id = 1, ClientId = 1, Date = new DateTime(2026, 1, 5), Amount = 200 },
                new Order { Id = 2, ClientId = 1, Date = new DateTime(2026, 1, 20), Amount = 350 },
                new Order { Id = 3, ClientId = 2, Date = new DateTime(2026, 1, 10), Amount = 150 },
                new Order { Id = 4, ClientId = 2, Date = new DateTime(2026, 2, 5), Amount = 900 },
                new Order { Id = 5, ClientId = 3, Date = new DateTime(2026, 1, 15), Amount = 1200 }
            };

            var totalPerClient = orders
                .GroupBy(o => o.ClientId)
                .Select(g => new
                {
                    Client = clients.First(c => c.Id == g.Key).Name,
                    TotalAmount = g.Sum(o => o.Amount)
                });

            foreach (var item in totalPerClient)
            {
                Console.WriteLine($"{item.Client}: Total = {item.TotalAmount}");
            }

            var topClient = totalPerClient.OrderByDescending(c => c.TotalAmount).First();
            Console.WriteLine($"Top client: {topClient.Client}, Amount: {topClient.TotalAmount}");

            var clientStats = orders
                .GroupBy(o => o.ClientId)
                .Select(g => new
                {
                    Client = clients.First(c => c.Id == g.Key).Name,
                    OrderCount = g.Count(),
                    AverageOrder = g.Average(o => o.Amount)
                });

            foreach (var item in clientStats)
            {
                Console.WriteLine($"{item.Client}: Orders = {item.OrderCount}, Average = {item.AverageOrder}");
            }

            var mostExpensiveOrders = orders
                .GroupBy(o => o.ClientId)
                .Select(g => new
                {
                    Client = clients.First(c => c.Id == g.Key).Name,
                    MostExpensive = g.OrderByDescending(o => o.Amount).First().Amount
                });

            foreach (var item in mostExpensiveOrders)
            {
                Console.WriteLine($"{item.Client}: Most Expensive Order = {item.MostExpensive}");
            }

            var richClients = orders
                .GroupBy(o => o.ClientId)
                .Where(g => g.Sum(o => o.Amount) > 1000 && g.Count() >= 2)
                .Select(g => clients.First(c => c.Id == g.Key).Name);

            Console.WriteLine("Rich clients:");
            foreach (var client in richClients)
            {
                Console.WriteLine(client);
            }

            var ordersByMonth = orders
                .GroupBy(o => new { o.Date.Year, o.Date.Month })
                .Select(g => new
                {
                    Year = g.Key.Year,
                    Month = g.Key.Month,
                    Count = g.Count(),
                    TotalAmount = g.Sum(o => o.Amount)
                });

            foreach (var item in ordersByMonth)
            {
                Console.WriteLine($"{item.Year}-{item.Month}: Orders = {item.Count}, Total = {item.TotalAmount}");
            }
        }
    }
}
