using WarehouseProject.Services;
using WarehouseProject.Models;

namespace WarehouseProject.UI
{
    public class WarehouseMenu
    {
        private readonly Warehouse _warehouse = new Warehouse();
        private readonly SortService _sortService = new SortService();

        public void Start()
        {
            while (true)
            {
                Console.WriteLine("\nWelcome to the Warehouse");
                Console.WriteLine("1 - Add New Product");
                Console.WriteLine("2 - Remove Product");
                Console.WriteLine("3 - Show all products");
                Console.WriteLine("4 - Sum price of all products");
                Console.WriteLine("5 - Sort products");
                Console.WriteLine("6 - Exit");

                if (!int.TryParse(Console.ReadLine(), out int choice))
                {
                    Console.WriteLine("Invalid number");
                    continue;
                }
                switch (choice)
                {
                    case 1:
                        AddProductsUI();
                        break;

                    case 2:
                        RemoveProductsUI();
                        break;

                    case 3:
                        ShowProductsUI();
                        break;

                    case 4:
                        ShowTotalPriceUI();
                        break;

                    case 5:
                        SortProductsUI();
                        break;

                    case 6:
                        return;

                    default:
                        Console.WriteLine("Invalid option");
                        break;
                }
            }
        }

        private void AddProductsUI()
        {
            while (true)
            {
                Console.WriteLine("\nWhat product do you want to add?");
                Console.WriteLine("1 - Food");
                Console.WriteLine("2 - Electronics");
                Console.WriteLine("3 - Clothing");
                Console.WriteLine("4 - Return");

                if (!int.TryParse(Console.ReadLine(), out int typeChoice))
                {
                    Console.WriteLine("Invalid number");
                    continue;
                }

                if (typeChoice == 4)
                    return;

                if (typeChoice < 1 || typeChoice > 3)
                {
                    Console.WriteLine("Invalid option");
                    continue;
                }

                Console.Write("Enter name: ");
                string name = Console.ReadLine();

                Console.Write("Enter price: ");
                if (!double.TryParse(Console.ReadLine(), out double price))
                {
                    Console.WriteLine("Invalid price");
                    continue;
                }

                // the UI creates the object, and the Warehouse only adds
                Product product =
                    typeChoice == 1 ? new Food(name, price) :
                    typeChoice == 2 ? new Electronics(name, price) :
                    new Clothing(name, price);

                _warehouse.AddProduct(product);
                Console.WriteLine($"{product.Name} was added to the warehouse");
            }
        }

        private void RemoveProductsUI()
        {
            ShowProductsUI();
            Console.Write("Enter product number to remove: ");

            if (!int.TryParse(Console.ReadLine(), out int index))
            {
                Console.WriteLine("Invalid number");
                return;
            }

            // ✅ НОВОЕ: out возвращает удалённый объект, если удаление успешно
            if (_warehouse.RemoveProduct(index, out Product removed))
            {
                Console.WriteLine($"{removed.Name} was deleted from the warehouse");
            }
            else
            {
                Console.WriteLine("Invalid product number");
            }
        }

        private void ShowProductsUI()
        {
            Console.WriteLine($"\nProducts in {_warehouse.WarehouseName}:");

            if (_warehouse.Products.Count == 0)
            {
                Console.WriteLine("(empty)");
                return;
            }

            for (int i = 0; i < _warehouse.Products.Count; i++)
            {
                var p = _warehouse.Products[i];
                Console.WriteLine($"{i} - {p.ProductType}, {p.Name}, {p.Price:F2}");
            }
        }

        private void ShowTotalPriceUI()
        {
            double total = _warehouse.GetTotalPrice();
            Console.WriteLine($"Sum price of all products: {total:F2}");
        }

        private void SortProductsUI()
        {
            Console.WriteLine("\nChoose algorithm:");
            Console.WriteLine("1 - Bubble");
            Console.WriteLine("2 - Selection");
            Console.WriteLine("3 - Insertion");
            Console.WriteLine("4 - SortInPlace");
            Console.WriteLine("5 - Linq");
            if (!int.TryParse(Console.ReadLine(), out int alg))
            {
                Console.WriteLine("Invalid number");
                return;
            }

            Console.WriteLine("Choose field:");
            Console.WriteLine("1 - Name");
            Console.WriteLine("2 - Price");
            if (!int.TryParse(Console.ReadLine(), out int field))
            {
                Console.WriteLine("Invalid number");
                return;
            }

            if (alg < 1 || alg > 5 || field < 1 || field > 2)
            {
                Console.WriteLine("Invalid option");
                return;
            }

            _sortService.SortProducts(
                _warehouse.Products,
                (SortAlgorithm)alg,   // convert a number to an enum
                (SortField)field
            );

            Console.WriteLine("Sorted!");
            ShowProductsUI();
        }
    }
}

