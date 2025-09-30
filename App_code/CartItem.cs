using System;

namespace SerenaSanctuary.Models   // <-- pick your project’s namespace
{
    [Serializable]
    public class CartItem
    {
        public decimal UnitPrice { get; set; }

        // Bridge so code using "Price" still works
        public decimal Price { get { return UnitPrice; } set { UnitPrice = value; } }

        public int ProductId { get; set; }
        public string ProductName { get; set; }
        public int Quantity { get; set; }
        public decimal total_amount { get { return UnitPrice * Quantity; } }
    }

}

