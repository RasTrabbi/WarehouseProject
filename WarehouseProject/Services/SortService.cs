using WarehouseProject.Models;
using System.Linq;

namespace WarehouseProject.Services
{
    // use enum - set of available values, to avoid accidental errors and and to get rid of the numbers in the menu.
    public enum SortField { Name = 1, Price = 2 }
    public enum SortAlgorithm { Bubble = 1, Selection = 2, Insertion = 3, SortInPlace = 4, Linq = 5 }

    public class SortService
    {
        public void SortProducts(List<Product> products, SortAlgorithm alg, SortField field)
        {
            // comparator - compares 2 products. Depending on the SortField, we compare by Price or Name.
            int Compare(Product a, Product b)
            {
                if (field == SortField.Price)
                    return a.Price.CompareTo(b.Price); // CompareTo compares numbers

                return string.Compare(a.Name, b.Name, StringComparison.Ordinal);
            }

            // switch by enum: choosing a sorting algorithm
            switch (alg)
            {
                case SortAlgorithm.Bubble:
                    Bubble(products, Compare);
                    break;

                case SortAlgorithm.Selection:
                    Selection(products, Compare);
                    break;

                case SortAlgorithm.Insertion:
                    Insertion(products, Compare);
                    break;

                case SortAlgorithm.SortInPlace:
                    // the built-in optimized option
                    products.Sort((a, b) => Compare(a, b));
                    break;
                case SortAlgorithm.Linq:
                    // LINQ creates a new list, after this rewrite the original 
                    var sorted = products
                        //
                        .OrderBy(p => p, Comparer<Product>.Create(Compare))
                        .ToList(); // create new list from sort data

                    products.Clear(); // clearing the original list
                    products.AddRange(sorted); // return elements back already sorted (from ToList)
                    break;
            }
        }
        private void Bubble(List<Product> a, Comparison<Product> cmp)
        {
            for (int i = 0; i < a.Count - 1; i++)
            {
                for (int j = 0; j < a.Count - 1 - i; j++)
                {
                    if (cmp(a[j], a[j + 1]) > 0)
                    {
                        var t = a[j];
                        a[j] = a[j + 1];
                        a[j + 1] = t;
                    }
                }
            }
        }

        private void Selection(List<Product> a, Comparison<Product> cmp)
        {
            for (int i = 0; i < a.Count - 1; i++)
            {
                int min = i;

                for (int j = i + 1; j < a.Count; j++)
                {
                    if (cmp(a[j], a[min]) < 0)
                        min = j;
                }

                if (min != i)
                {
                    var t = a[i];
                    a[i] = a[min];
                    a[min] = t;
                }
            }
        }

        private void Insertion(List<Product> a, Comparison<Product> cmp)
        {
            for (int i = 1; i < a.Count; i++)
            {
                var key = a[i];
                int j = i - 1;

                while (j >= 0 && cmp(a[j], key) > 0)
                {
                    a[j + 1] = a[j];
                    j--;
                }

                a[j + 1] = key;
            }
        }
    }
}
