namespace C__Advanced_02
{
    internal class Program
    {
        // ================= Task 01 : Smart Product Search =================
        // I used Func<Product, bool> because the filter takes a product
        // and returns true or false. The caller sends any lambda,
        // so this method never needs to change.
        static List<Product> SearchProducts(List<Product> products, Func<Product, bool> filter)
        {
            List<Product> result = new List<Product>();

            foreach (Product p in products)
            {
                if (filter(p))
                {
                    result.Add(p);
                }
            }

            return result;
        }

        // ================= Task 03 : Custom Report Generator =================

        // 3.1 I used Action<Product> because we only do something with each
        // product (print it) and we don't return anything.
        static void PrintReport(List<Product> products, Action<Product> action)
        {
            foreach (Product p in products)
            {
                action(p);
            }
        }

        // 3.2 I used Func<Product, string> because we convert each product
        // into a new value (a string), so the delegate must return something.
        static List<string> TransformProducts(List<Product> products, Func<Product, string> transform)
        {
            List<string> result = new List<string>();

            foreach (Product p in products)
            {
                result.Add(transform(p));
            }

            return result;
        }

        // 3.3 I used Predicate<Product> because it is a yes/no condition
        // on one product (takes a Product, returns bool).
        static List<Product> FilterProducts(List<Product> products, Predicate<Product> condition)
        {
            List<Product> result = new List<Product>();

            foreach (Product p in products)
            {
                if (condition(p))
                {
                    result.Add(p);
                }
            }

            return result;
        }

        static void PrintProducts(string title, List<Product> products)
        {
            Console.WriteLine("--- " + title + " ---");
            foreach (Product p in products)
            {
                Console.WriteLine(p.Name + " - $" + p.Price + " (Stock: " + p.Stock + ")");
            }
            Console.WriteLine();
        }

        static void Main(string[] args)
        {
            // Product Catalog (starter code)
            List<Product> catalog = new List<Product>()
            {
                new Product { Id=1, Name="Laptop", Category="Electronics", Price=1200, Stock=10 },
                new Product { Id=2, Name="Phone", Category="Electronics", Price=800, Stock=25 },
                new Product { Id=3, Name="T-Shirt", Category="Clothing", Price=30, Stock=100 },
                new Product { Id=4, Name="Jeans", Category="Clothing", Price=60, Stock=50 },
                new Product { Id=5, Name="Chocolate", Category="Food", Price=5, Stock=200 },
                new Product { Id=6, Name="Coffee Beans", Category="Food", Price=15, Stock=80 },
                new Product { Id=7, Name="C# Book", Category="Books", Price=45, Stock=30 },
                new Product { Id=8, Name="Novel", Category="Books", Price=20, Stock=60 },
                new Product { Id=9, Name="Headphones", Category="Electronics", Price=150, Stock=40 },
                new Product { Id=10, Name="Jacket", Category="Clothing", Price=120, Stock=15 }
            };

            // ---------- Task 01 ----------
            // 1. All Electronics products
            List<Product> electronics = SearchProducts(catalog, p => p.Category == "Electronics");
            PrintProducts("Electronics", electronics);

            // 2. Products cheaper than $50
            List<Product> under50 = SearchProducts(catalog, p => p.Price < 50);
            PrintProducts("Under $50", under50);

            // 3. Products in stock
            List<Product> inStock = SearchProducts(catalog, p => p.Stock > 0);
            PrintProducts("In Stock", inStock);

            // 4. Clothing products under $100
            List<Product> clothing = SearchProducts(catalog, p => p.Category == "Clothing" && p.Price < 100);
            PrintProducts("Clothing Under $100", clothing);

            // ---------- Task 03 ----------
            // Scenario 1: Short Report
            Console.WriteLine("--- Short Report ---");
            PrintReport(catalog, p => Console.WriteLine(p.Name + " - $" + p.Price));
            Console.WriteLine();

            // Scenario 2: Detailed Report
            Console.WriteLine("--- Detailed Report ---");
            PrintReport(catalog, p => Console.WriteLine("[" + p.Category + "] " + p.Name + " | Price: $" + p.Price + " | Stock: " + p.Stock));
            Console.WriteLine();

            // Scenario 3: Summary List
            Console.WriteLine("--- Summary List ---");
            List<string> summaries = TransformProducts(catalog, p => p.Name + " ($" + p.Price + ")");
            foreach (string s in summaries)
            {
                Console.WriteLine(s);
            }
            Console.WriteLine();

            // Scenario 4: Price Labels
            Console.WriteLine("--- Price Labels ---");
            List<string> labels = TransformProducts(catalog, p => p.Price > 100 ? "Expensive!" : "Affordable");
            for (int i = 0; i < catalog.Count; i++)
            {
                Console.WriteLine(catalog[i].Name + ": " + labels[i]);
            }
            Console.WriteLine();

            // Scenario 5: Low-Stock Alert
            Console.WriteLine("--- Low-Stock Alert ---");
            List<Product> lowStock = FilterProducts(catalog, p => p.Stock < 20);
            foreach (Product p in lowStock)
            {
                Console.WriteLine("[LOW STOCK] " + p.Name + ": only " + p.Stock + " left!");
            }
        }
    }
}