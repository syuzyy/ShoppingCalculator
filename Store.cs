using System;

namespace ShoppingCalculator
{
    public class Store
    {
        private List<Item> items = new List<Item>();
        private int counter = 0;

        public void AddItem(Item item)
        {
            items.Add(item);
        }
        public Bill Order(int id, User user, int quantity)
        {
            Item chosenitem = null;
            foreach (Item item in items)
            {
                if (item.Id == id)
                {
                    chosenitem = item;
                    break;
                }
            }

            if (chosenitem == null)
            {
                Console.WriteLine("Item not found");
                return null;
            }

            double price = Discount(chosenitem, quantity);

            if (user.Wallet < price)
            {
                Console.WriteLine("you dont have enough money");
                return null;
            }
            BillItem billItem = new BillItem
            {
                Item = chosenitem,
                Quantity = quantity
            };

            Bill bill = new Bill();
            bill.Id = ++counter;
            bill.Items.Add(billItem);
            bill.Total = price;

            user.Wallet -= price;

            return bill;
        }

        public double Discount(Item item, int quantity)
        {
            double subtotal = item.Price * quantity;

            double discount = 0;

            if (subtotal > 100)
            {
                discount = (subtotal * 10) / 100;
            }

            double total = subtotal - discount;

            return total;
        }
    }
}
