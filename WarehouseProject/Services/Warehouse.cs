using WarehouseProject.Models;
using WarehouseProject.UI;
using System;

namespace WarehouseProject.Services
{
    public class Warehouse
    {
        public string WarehouseName { get; set; } = "Unnamed Warehouse";

        //use get - to avoid overwriting errors 
        public List<Product> Products { get; } = new List<Product>();

        public void AddProduct(Product product)
        {
            Products.Add(product);
        }

        // return bool — successfully deleted or not
        public bool RemoveProduct(int index, out Product removed)
        {
            removed = null;

            if (index < 0 || index >= Products.Count)
                return false;

            removed = Products[index];
            Products.RemoveAt(index);
            return true;
        }
        public double GetTotalPrice()
        {
            double sum = 0;
            foreach (var product in Products)
                sum += product.Price;
            return sum;
        }
    }
}
