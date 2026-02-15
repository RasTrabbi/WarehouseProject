using Xunit;
using WarehouseProject.Services;
using WarehouseProject.Models;
using System.Collections.Generic;

namespace Tests_for_WarehouseProject
{
    public class SortServiceTests
    {
        [Fact]
        public void SortProducts_ByPrice_Bubble_ShouldSortAscending()
        {
            // Arrange
            var sortService = new SortService();
            var list = new List<Product>
            {
                new Food("A", 10),
                new Food("B", 2),
                new Food("C", 5),
            };

            // Act
            sortService.SortProducts(list, SortAlgorithm.Bubble, SortField.Price);

            // Assert
            Assert.Equal(2, list[0].Price);
            Assert.Equal(5, list[1].Price);
            Assert.Equal(10, list[2].Price);
        }

        [Fact]
        public void SortProducts_ByName_Linq_ShouldSortAscending()
        {
            // Arrange
            var sortService = new SortService();
            var list = new List<Product>
            {
                new Food("Orange", 3),
                new Food("Apple", 2),
                new Food("Banana", 1),
            };

            // Act
            sortService.SortProducts(list, SortAlgorithm.Linq, SortField.Name);

            // Assert
            Assert.Equal("Apple", list[0].Name);
            Assert.Equal("Banana", list[1].Name);
            Assert.Equal("Orange", list[2].Name);
        }
    }
}
