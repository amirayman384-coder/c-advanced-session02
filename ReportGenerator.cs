using System;
using System.Collections.Generic;
using System.Text;

namespace C__Advanced_02
{
    internal static class ReportGenerator
    {
        // Task 03: Custom Report Generator (use the built-in delegates)

        // 3.1 Print Reports
        // Accepts the product list and an Action. Loops through all products and
        // calls the action on each one. The caller decides what to print.
        //
        // Delegate used: Action<Product>
        // Why: we only DO something with each product (print it) and return nothing,
        //      so Action is the right built-in delegate.
        public static void PrintReport(List<Product> products, Action<Product> printAction)
        {
            foreach (Product p in products)
                printAction(p);
        }

        // 3.2 Transform Products
        // Accepts the product list and a Func. Returns a List by applying the
        // function to each product.
        //
        // Delegate used: Func<Product, TResult>
        // Why: we convert each product into a new value (a string here), so we need
        //      a delegate that RETURNS a value. Func<Product, TResult> does that.
        public static List<TResult> TransformProducts<TResult>(List<Product> products, Func<Product, TResult> transform)
        {
            List<TResult> result = new List<TResult>();

            foreach (Product p in products)
                result.Add(transform(p));

            return result;
        }

        // 3.3 Filter Products
        // Accepts the product list and a Predicate. Returns the products that match.
        //
        // Delegate used: Predicate<Product>
        // Why: a Predicate always takes one value and returns bool, which is exactly
        //      a yes/no condition on a product.
        public static List<Product> FilterProducts(List<Product> products, Predicate<Product> condition)
        {
            List<Product> result = new List<Product>();

            foreach (Product p in products)
            {
                if (condition(p))
                    result.Add(p);
            }

            return result;
        }
    }
}