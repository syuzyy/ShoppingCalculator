using System;

namespace ShoppingCalculator
{
    public class Bill
    {
        public int Id { get; set; }
        public List<BillItem> Items { get; set; } = new List<BillItem>();
        public double Total { get; set; }
    }
}
