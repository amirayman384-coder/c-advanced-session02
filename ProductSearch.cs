using System;
using System.Collections.Generic;
using System.Text;

namespace C__Advanced_02
{
    internal static class ProductSearch
    {
        // Task 01: Smart Product Search
        // Write a single method called SearchProducts that accepts the product list
        // (List<Product>) and a delegate for the filter condition (Func<Product, bool>).
        // It returns a List containing only the products that satisfy the condition.
        //
        // Delegate used: Func<Product, bool>
        // Why: the filter takes a Product and returns true/false, so the built-in Func
        //      fits exactly. The caller passes any lambda, and this method never changes.

        public static List<Product> SearchProducts(List<Product> products, Func<Product, bool> filter)
        {
            List<Product> result = new List<Product>();

            foreach (Product p in products)
            {
                if (filter(p))
                    result.Add(p);
            }

            return result;
        }
    }
}