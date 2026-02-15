using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WarehouseProject.Models
{
    public class Food : Product
    {
        public override string Name { get; set; }
        public override double Price { get; set; }
        public override string ProductType { get; } = "Food";

        public Food(string name, double price)
        {
            Name = name;
            Price = price;
        }
    }
}
