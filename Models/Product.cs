using System;

namespace ProductInventoryManager.Models
{
    public class Product
    {
        public int ProductId { get; }
        public string Name { get; set; }
        public decimal Price { get; set; } 

        public Product(int productId, string name, decimal price)
        {
            ProductId = productId;
            Name = name ?? throw new ArgumentNullException(nameof(name));
            Price = price;
        }

        public override string ToString()
        {
            return $"ID: {ProductId}\t{Name}\tPrice: R{Price:N2}";
        }
    }
}
