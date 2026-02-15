using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WarehouseProject.Models
{
    public class Electronics : Product
    {
        public override string Name { get; set; }
        public override double Price { get; set; }
        public override string ProductType { get; } = "Electronics";
        public Electronics(string name, double price)
        {
            Name = name;
            Price = price;
        }
    }
}
