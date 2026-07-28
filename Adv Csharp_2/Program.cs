namespace Adv_Csharp_2;

internal class Program
{
    static void Main(string[] args)
    {
        List<Product> products = ProductCatalog.GetProducts();

        // ══════════════════════════════════════════════════════
        // TASK 01 OUTPUT
        // ══════════════════════════════════════════════════════

        Console.WriteLine("═══════════════════════════════════════");
        Console.WriteLine("          TASK 01: PRODUCT SEARCH      ");
        Console.WriteLine("═══════════════════════════════════════");

        // Search 1 — All Electronics
        // Lambda: returns true if Category is "Electronics"
        Console.WriteLine("\nSearch 1: Electronics Products");
        Console.WriteLine("─────────────────────────────────");
        List<Product> electronics = ProductSearch.SearchProducts(
            products,
            p => p.Category == "Electronics"
        );
        foreach (Product p in electronics)
            Console.WriteLine($"  {p}");

        // Search 2 — Products cheaper than $50
        // Lambda: returns true if Price < 50
        Console.WriteLine("\n Search 2: Products Cheaper Than $50");
        Console.WriteLine("──────────────────────────────────────");
        List<Product> cheap = ProductSearch.SearchProducts(
            products,
            p => p.Price < 50
        );
        foreach (Product p in cheap)
            Console.WriteLine($"  {p}");

        // Search 3 — Products in stock (Stock > 0)
        // Lambda: returns true if Stock is greater than 0
        Console.WriteLine("\n Search 3: Products In Stock");
        Console.WriteLine("──────────────────────────────");
        List<Product> inStock = ProductSearch.SearchProducts(
            products,
            p => p.Stock > 0
        );
        foreach (Product p in inStock)
            Console.WriteLine($"  {p}");

        // Search 4 — Clothing products under $100
        // Lambda: combines TWO conditions with &&
        Console.WriteLine("\n Search 4: Clothing Under $100");
        Console.WriteLine("─────────────────────────────────");
        List<Product> clothingUnder100 = ProductSearch.SearchProducts(
            products,
            p => p.Category == "Clothing" && p.Price < 100
        );
        foreach (Product p in clothingUnder100)
            Console.WriteLine($"  {p}");

        // ══════════════════════════════════════════════════════
        // TASK 03 OUTPUT
        // ══════════════════════════════════════════════════════

        Console.WriteLine("\n═══════════════════════════════════════");
        Console.WriteLine("       TASK 03: REPORT GENERATOR       ");
        Console.WriteLine("═══════════════════════════════════════");

        // 3.1 PrintReport

        // Scenario 1 — Short Report: Name - $Price
        // Action<Product> lambda: prints one-line summary
        Console.WriteLine("\n Scenario 1: Short Report");
        Console.WriteLine("───────────────────────────");
        ReportEngine.PrintReport(
            products,
            p => Console.WriteLine($"  {p.Name} - ${p.Price}")
        );

        // Scenario 2 — Detailed Report: [Category] Name | Price: $X | Stock: Y
        // Action<Product> lambda: prints full details
        Console.WriteLine("\n Scenario 2: Detailed Report");
        Console.WriteLine("──────────────────────────────");
        ReportEngine.PrintReport(
            products,
            p => Console.WriteLine(
                $"  [{p.Category}] {p.Name} | " +
                $"Price: ${p.Price} | Stock: {p.Stock}")
        );

        //3.2 TransformProducts 

        // Scenario 3 — Summary List: "Laptop ($1200)"
        // Func<Product,string> lambda: formats product as summary string
        Console.WriteLine("\n Scenario 3: Summary List");
        Console.WriteLine("───────────────────────────");
        List<string> summaries = ReportEngine.TransformProducts(
            products,
            p => $"{p.Name} (${p.Price})"
        );
        foreach (string s in summaries)
            Console.WriteLine($"  {s}");

        // Scenario 4 — Price Label: "Expensive!" / "Affordable"
        // Func<Product,string> lambda: returns label based on price
        Console.WriteLine("\n Scenario 4: Price Labels");
        Console.WriteLine("────────────────────────────");
        List<string> labels = ReportEngine.TransformProducts(
            products,
            p => p.Price > 100
                ? $"{p.Name}: Expensive!"
                : $"{p.Name}: Affordable"
        );
        foreach (string label in labels)
            Console.WriteLine($"  {label}");

        //3.3 FilterProducts 

        // Scenario 5 — Low Stock Alert: Stock < 20
        // Predicate<Product> lambda: true if Stock < 20
        Console.WriteLine("\n Scenario 5: Low-Stock Alert");
        Console.WriteLine("────────────────────────────────");
        List<Product> lowStock = ReportEngine.FilterProducts(
            products,
            p => p.Stock < 20
        );
        foreach (Product p in lowStock)
            Console.WriteLine(
                $"  [LOW STOCK] {p.Name}: only {p.Stock} left!");
    }
}
