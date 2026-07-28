namespace Adv_Csharp_2;
// ═══════════════════════════════════════════════════════════════
// TASK 01 — SMART PRODUCT SEARCH
// ═══════════════════════════════════════════════════════════════

/*
 * WHY Func<Product, bool>?
 * ─────────────────────────
 * The manager wants ONE search method that works for ANY filter
 * now and in the future, without modifying this method.
 *
 * Func<Product, bool> is a built-in delegate that:
 *   - Accepts a Product as input
 *   - Returns bool (true = keep, false = skip)
 *
 * The caller passes a LAMBDA to define the filter logic.
 * This follows the Open/Closed Principle:
 *   OPEN for extension (new lambdas) but CLOSED for modification.
 */

public class ProductSearch
{
    // Single method — caller controls the filter via Func<Product,bool>
    public static List<Product> SearchProducts(
        List<Product> products,
        Func<Product, bool> filter)  // ← delegate parameter
    {
        List<Product> results = new List<Product>();

        foreach (Product p in products)
        {
            if (filter(p))           // invoke the delegate on each product
                results.Add(p);
        }

        return results;
    }
}
