namespace Adv_Csharp_2
{
    public class ReportEngine
    {
        //3.1  PrintReport
    /*
     * WHY Action<Product>?
     * ─────────────────────
     * Action<T> is a built-in delegate that:
     *   - Accepts a parameter (Product)
     *   - Returns NOTHING (void)
     *
     * Perfect for "do something with each product" — the caller
     * decides WHAT to print by passing a lambda.
     * The method itself never needs to know the format.
     */
    public static void PrintReport(
        List<Product> products,
        Action<Product> action)      
        {
            foreach (Product p in products)
                action(p);               // invoke the action on each product
        }

        //3.2  TransformProducts
        /*
         * WHY Func<Product, string>?
         * ───────────────────────────
         * Func<TInput, TOutput> is a built-in delegate that:
         *   - Accepts a Product
         *   - Returns a transformed value (string here)
         *
         * Perfect for CONVERTING each product into a new form.
         * The caller defines the transformation logic via lambda.
         */
        public static List<string> TransformProducts(
            List<Product> products,
            Func<Product, string> transform) 
        {
            List<string> results = new List<string>();

            foreach (Product p in products)
                results.Add(transform(p));   // apply transformation to each

            return results;
        }

        // 3.3  FilterProducts
        /*
         * WHY Predicate<Product>?
         * ────────────────────────
         * Predicate<T> is a built-in delegate that:
         *   - Accepts a T (Product)
         *   - Returns bool (true = match, false = skip)
         *
         * It is SEMANTICALLY CLEAREST for filtering/matching scenarios.
         * While Func<Product,bool> does the same thing, Predicate<T>
         * makes the intent ("does this product match?") more readable.
         */
        public static List<Product> FilterProducts(
            List<Product> products,
            Predicate<Product> condition)  
        {
            List<Product> results = new List<Product>();

            foreach (Product p in products)
            {
                if (condition(p))           
                    results.Add(p);
            }

            return results;
        }
    }
}
