using System;
using System.Collections.Generic;
using ProductInventoryManager.Models;

namespace ProductInventoryManager.Core
{
    public class InventoryManager : IInventoryManager
    {
        private readonly Dictionary<int, Product> _products = new();

        public void InitializeSampleData()
        {
            AddProduct(new Product(1, "Ice Cream", 19m));
            AddProduct(new Product(2, "Waffle with Ice Cream", 92m));
            AddProduct(new Product(3, "Slice of Chocolate Cake", 53m));
            AddProduct(new Product(4, "Chocolate Mousse", 75m));
            AddProduct(new Product(5, "3 Pancakes with cinnamon", 20m));
            AddProduct(new Product(6, "Coffee", 32m));
            AddProduct(new Product(7, "Iced Latte", 40m));
            AddProduct(new Product(8, "Cuppachino", 45m));
            AddProduct(new Product(9, "Coke/ Coke Zero/ Coke Light", 22m));
            AddProduct(new Product(10, "Pecan Nut Pie", 70m));
        }

        public bool AddProduct(Product product)
        {
            if (product == null) throw new ArgumentNullException(nameof(product));
            if (_products.ContainsKey(product.ProductId)) return false;
            _products[product.ProductId] = product;
            return true;
        }

        public bool UpdateProduct(int productId, string newName, decimal? newPrice)
        {
            if (!_products.TryGetValue(productId, out var existing)) return false;
            if (!string.IsNullOrWhiteSpace(newName)) existing.Name = newName;
            if (newPrice.HasValue) existing.Price = newPrice.Value;
            return true;
        }

        public bool RemoveProduct(int productId)
        {
            return _products.Remove(productId);
        }

        public bool GetProduct(int productId, out Product product)
        {
            return _products.TryGetValue(productId, out product);
        }

        public IEnumerable<Product> GetAllProducts()
        {
            return _products.Values;
        }
    }
}
