using Xunit;
using WarehouseProject.Services;
using WarehouseProject.Models;

namespace Tests_for_WarehouseProject
{
    public class WarehouseTests
    {
        [Fact]
        public void AddProduct_shouldIncreaseCount()
        {
            // Arrange 
            var warehouse = new Warehouse();
            var product = new Food("Apple", 2.5);

            // Act
            warehouse.AddProduct(product);

            // Assert
            Assert.Single(warehouse.Products); // список содержит ровно 1 элемент
            Assert.Same(product, warehouse.Products[0]); // это тот же объект (ссылка), который добавл€ли
        }

        [Fact]
        public void RemoveProduct_ValidIndex_shouldReturnTrue_AndOutRemoved()
        {
            // Arrange
            var warehouse = new Warehouse();
            var p1 = new Food("Bread", 1.0);
            var p2 = new Electronics("Phone", 500.0);
            warehouse.AddProduct(p1);
            warehouse.AddProduct(p2);

            // Act
            // out Product removed - записываем в removed удаленный объект
            // также возвращаем true/false 
            bool result = warehouse.RemoveProduct(1, out Product removed);

            //Assert
            Assert.True(result);
            Assert.Same(p2, removed);
            Assert.Single(warehouse.Products);
            Assert.Same(p1, warehouse.Products[0]);
        }

        [Fact]
        public void RemoveProduct_invalidIndex_shouldReturn_false_AndOutNull()
        {
            // Arrange
            var warehouse = new Warehouse();
            warehouse.AddProduct(new Food("Milk", 2.0));

            // Act
            bool result = warehouse.RemoveProduct(999, out Product removed);

            // Assert
            Assert.False(result);
            Assert.Null(removed);
            Assert.Single(warehouse.Products);
        }

        [Fact]
        public void GetTotalPrice_ShouldReturnSum()
        {
            // Arrange
            var warehouse = new Warehouse();
            warehouse.AddProduct(new Food("A", 10));
            warehouse.AddProduct(new Food("B", 5.5));
            warehouse.AddProduct(new Clothing("C", 2));

            // Act
            double total = warehouse.GetTotalPrice();

            //Assert
            Assert.Equal(17.5, total, precision: 10);
            // precision Ч допустима€ точность сравнени€ double дл€ избежаени€ проблем с точностью 
        }
    }
}
