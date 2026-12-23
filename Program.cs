namespace C__Advanced_02
{
    internal class Program
    {
        static void PrintProducts(string title, List<Product> products)
        {
            Console.WriteLine($"--- {title} ---");
            foreach (Product p in products)
                Console.WriteLine($"{p.Name} - ${p.Price} (Stock: {p.Stock})");
            Console.WriteLine();
        }

        static void Main(string[] args)
        {
            List<Product> catalog = ProductCatalog.GetCatalog();

            // ================= Task 01 : Smart Product Search =================
            // Same method, four different lambdas.

            PrintProducts("Electronics",
                ProductSearch.SearchProducts(catalog, p => p.Category == "Electronics"));

            PrintProducts("Under $50",
                ProductSearch.SearchProducts(catalog, p => p.Price < 50));

            PrintProducts("In Stock",
                ProductSearch.SearchProducts(catalog, p => p.Stock > 0));

            PrintProducts("Clothing Under $100",
                ProductSearch.SearchProducts(catalog, p => p.Category == "Clothing" && p.Price < 100));

            // ================= Task 03 : Custom Report Generator =================

            // 3.1 Scenario 1: Short Report
            Console.WriteLine("--- Short Report ---");
            ReportGenerator.PrintReport(catalog, p => Console.WriteLine($"{p.Name} - ${p.Price}"));
            Console.WriteLine();

            // 3.1 Scenario 2: Detailed Report
            Console.WriteLine("--- Detailed Report ---");
            ReportGenerator.PrintReport(catalog, p =>
                Console.WriteLine($"[{p.Category}] {p.Name} | Price: ${p.Price} | Stock: {p.Stock}"));
            Console.WriteLine();

            // 3.2 Scenario 3: Summary List
            Console.WriteLine("--- Summary List ---");
            List<string> summaries = ReportGenerator.TransformProducts(catalog, p => $"{p.Name} (${p.Price})");
            foreach (string s in summaries)
                Console.WriteLine(s);
            Console.WriteLine();

            // 3.2 Scenario 4: Price Label
            Console.WriteLine("--- Price Labels ---");
            List<string> labels = ReportGenerator.TransformProducts(catalog,
                p => p.Price > 100 ? "Expensive!" : "Affordable");
            for (int i = 0; i < catalog.Count; i++)
                Console.WriteLine($"{catalog[i].Name}: {labels[i]}");
            Console.WriteLine();

            // 3.3 Scenario 5: Low-Stock Alert
            Console.WriteLine("--- Low-Stock Alert ---");
            List<Product> lowStock = ReportGenerator.FilterProducts(catalog, p => p.Stock < 20);
            foreach (Product p in lowStock)
                Console.WriteLine($"[LOW STOCK] {p.Name}: only {p.Stock} left!");
        }
    }
}