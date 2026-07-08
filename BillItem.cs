using System;

namespace ShoppingCalculator
{
    public class BillItem
    {
        public Item Item { get; set; }
        public int Quantity { get; set; }
        public double SubTotal
        {
            get
            {
                return Item.Price * Quantity;
            }
        }
    }
}
