namespace DalTest
{
    using DalFacade.DalApi;
    using DO;

    public static class Initialization
    {
        private static IDal s_dal;

        private static void createProducts()
        {
            if (s_dal is null)
                return;

            s_dal.Product.Create(new Product(0, "חולצה מכופתרת", Category.Shirts, 120.0, 20)); 
            s_dal.Product.Create(new Product(0, "מכנסיים מחויטים", Category.Pants, 150.0, 15));
            s_dal.Product.Create(new Product(0, "שמלת שבת", Category.Dresses, 250.0, 10));
            s_dal.Product.Create(new Product(0, "חצאית קפלים", Category.Skirts, 130.0, 18));
            s_dal.Product.Create(new Product(0, "פיג'מה כותנה", Category.Pajamas, 90.0, 25)); 
        }

        private static void createCustomers()
        {
            if (s_dal is null)
                return;

            s_dal.Customer.Create(new Customer(123456789, "יוסי כהן", "רחוב הרב קוק 10, ירושלים", "052-1234567")); 
            s_dal.Customer.Create(new Customer(234567890, "דוד לוי", "רחוב רבי עקיבא 25, בני ברק", "053-2345678"));
            s_dal.Customer.Create(new Customer(345678901, "אברהם ישראלי", "רחוב הנביאים 5, חיפה", "054-3456789")); 
        }

        private static void createSales()
        {
            if (s_dal is null)
                return;

            List<Product?> products = s_dal.Product.ReadAll().ToList();
            if (products.Count == 0 || products[0] is null)
                return;

            DateTime now = DateTime.Now;

            s_dal.Sale.Create(new Sale(0, products[0]!.ID, 2, 200.0, true, now.AddDays(-3), now.AddDays(20)));

            if (products.Count > 1 && products[1] is not null)
            {
                s_dal.Sale.Create(new Sale(0, products[1]!.ID, 3, 390.0, false, now.AddDays(-1), now.AddDays(14))); 
            }
        }

        public static void Initialize(IDal dal)
        {
            s_dal = dal;

            createProducts();
            createCustomers();
            createSales();
        }
    }
}