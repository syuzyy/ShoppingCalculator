using System;

namespace ShoppingCalculator
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var store = new Store();

            store.AddItem(new Item { Id = 1, Name = "kinder", Price = 50 });

            var user = new User { Id = 1, Name = "Syuzanna", Wallet = 200 };

            var bill = store.Order(1, user, 3);

            if (bill != null)
            {
                Console.WriteLine($"Total: {bill.Total}");
                Console.WriteLine($"Wallet remain: {user.Wallet}");
            }
        }

    }
}
