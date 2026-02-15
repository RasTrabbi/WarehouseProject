using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WarehouseProject.Models
{
    public abstract class Product : IProduct
    {
        public abstract string Name { get; set; }
        public abstract double Price { get; set; }
        public abstract string ProductType { get; }
    }
}
