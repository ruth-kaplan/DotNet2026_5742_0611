namespace DalList;
using DalFacade.DalApi;
using DalTest;
using DO;

public delegate T AskFunc<T>(int id = 0);

internal class Program
{
    private static readonly IDal s_dal = new DalList();

    private static int ShowMainMenu()
    {
        Console.WriteLine("Select entity:");
        Console.WriteLine("0 - Exit");
        Console.WriteLine("1 - Customer");
        Console.WriteLine("2 - Product");
        Console.WriteLine("3 - Sale");

        int.TryParse(Console.ReadLine(), out int choice);
        return choice;
    }
    private static void ShowCRUD<T>(string entity, ICrud<T> crud, AskFunc<T> askFunc) where T : class
    {
        int choice;
        do
        {
            Console.WriteLine($"{entity} CRUD:");
            Console.WriteLine("0 - Back");
            Console.WriteLine("1 - Create");
            Console.WriteLine("2 - Read");
            Console.WriteLine("3 - ReadAll");
            Console.WriteLine("4 - Update");
            Console.WriteLine("5 - Delete");

            int.TryParse(Console.ReadLine(), out choice);

            try
            {
                switch (choice)
                {
                    case 0:
                        break;
                    case 1:
                        Create(crud, askFunc);
                        break;
                    case 2:
                        Read(crud);
                        break;
                    case 3:
                        ReadAll(crud);
                        break;
                    case 4:
                        Update(crud, askFunc);
                        break;
                    case 5:
                        Delete(crud);
                        break;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
        } while (choice != 0);
    }
    private static Customer AskCustomer(int id = 0)
    {
        int customerId = id;
        if (customerId == 0)
        {
            Console.Write("Enter ID: ");
            int.TryParse(Console.ReadLine(), out customerId);
        }

        Console.Write("Enter Name: ");
        string name = Console.ReadLine();

        Console.Write("Enter Address: ");
        string address = Console.ReadLine();

        Console.Write("Enter Phone: ");
        string phone = Console.ReadLine();

        return new Customer(customerId, name, address, phone);
    }
    private static Product AskProduct(int id = 0)
    {
        int productId = id;

        Console.Write("Enter Name: ");
        string name = Console.ReadLine();

        Console.Write("Enter Category (0-Shirts, 1-Pants, 2-Dresses, 3-Skirts, 4-Pajamas): ");
        int.TryParse(Console.ReadLine(), out int categoryChoice);
        Category category = (Category)categoryChoice;

        Console.Write("Enter Price: ");
        double.TryParse(Console.ReadLine(), out double price);

        Console.Write("Enter InStock: ");
        int.TryParse(Console.ReadLine(), out int inStock);

        return new Product(productId, name, category, price, inStock);
    }
    private static Sale AskSale(int id = 0)
    {
        int saleId = id;

        Console.Write("Enter Product ID: ");
        int.TryParse(Console.ReadLine(), out int productId);

        Console.Write("Enter Required Quantity: ");
        int.TryParse(Console.ReadLine(), out int requiredQuantity);

        Console.Write("Enter Total Price: ");
        double.TryParse(Console.ReadLine(), out double totalPrice);

        Console.Write("Is For Club Members (true/false): ");
        bool.TryParse(Console.ReadLine(), out bool isForClubMembers);

        Console.Write("Enter Start Date: ");
        DateTime.TryParse(Console.ReadLine(), out DateTime startDate);

        Console.Write("Enter End Date: ");
        DateTime.TryParse(Console.ReadLine(), out DateTime endDate);

        return new Sale(saleId, productId, requiredQuantity, totalPrice, isForClubMembers, startDate, endDate);
    }
    private static void Create<T>(ICrud<T> crud, AskFunc<T> askFunc) where T : class
    {
        T item = askFunc(0);
        int id = crud.Create(item);
        Console.WriteLine($"Created successfully (ID: {id})");
    }
    private static void Read<T>(ICrud<T> crud) where T : class
    {
        Console.Write("Enter ID: ");
        int.TryParse(Console.ReadLine(), out int id);
        T? item = crud.Read(id);
        Console.WriteLine(item);
    }
    private static void ReadAll<T>(ICrud<T> crud) where T : class
    {
        foreach (var item in crud.ReadAll())
        {
            Console.WriteLine(item);
        }
    }
    private static void Update<T>(ICrud<T> crud, AskFunc<T> askFunc) where T : class
    {
        Console.Write("Enter ID to update: ");
        int.TryParse(Console.ReadLine(), out int id);
        T item = askFunc(id);
        crud.Update(item);
        Console.WriteLine("Updated successfully");
    }
    private static void Delete<T>(ICrud<T> crud) where T : class
    {
        Console.Write("Enter ID to delete: ");
        int.TryParse(Console.ReadLine(), out int id);
        crud.Delete(id);
        Console.WriteLine("Deleted successfully");
    }
    static void Main(string[] args)
    {

        try
        {
            Initialization.Initialize(s_dal);

            int choice;
            do
            {
                choice = ShowMainMenu();
                switch (choice)
                {
                    case 0:
                        break;
                    case 1:
                        ShowCRUD("Customer", s_dal.Customer, AskCustomer);
                        break;
                    case 2:
                        ShowCRUD("Product", s_dal.Product, AskProduct);
                        break;
                    case 3:
                        ShowCRUD("Sale", s_dal.Sale, AskSale);
                        break;
                }
            } while (choice != 0);
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
        }

    }
}



