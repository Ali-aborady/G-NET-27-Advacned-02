namespace Adv_Csharp_2;
    public class ProductCatalog
    {
        public static List<Product> GetProducts()
        {
            return new List<Product>
        {
            new Product(1,  "Laptop",          "Electronics", 1200.00, 15),
            new Product(2,  "Headphones",       "Electronics",   85.00, 40),
            new Product(3,  "T-Shirt",          "Clothing",      25.00, 100),
            new Product(4,  "Running Shoes",    "Clothing",      90.00,  30),
            new Product(5,  "Coffee Maker",     "Appliances",    45.00,  12),
            new Product(6,  "Desk Lamp",        "Appliances",    30.00,   0),
            new Product(7,  "Jeans",            "Clothing",      60.00,  50),
            new Product(8,  "Smartphone",       "Electronics",  800.00,  20),
            new Product(9,  "Blender",          "Appliances",    55.00,   8),
            new Product(10, "Wireless Mouse",   "Electronics",   35.00,  60),
        };
        }
    }
