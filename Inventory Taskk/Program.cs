
namespace Inventory_Taskk
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Inventory<Product> products=new Inventory<Product>();
            Product p1 = new Product { Name = "Laptop", Price = 999.99 };
            Product p2= new Product { Name = "Smartphone", Price = 499.99 };
            Product p3=new Product { Name= "Headphones", Price = 199.99 };

            products.AddItem(p1);
            products.AddItem(p2);
            products.AddItem(p3);

            products.RemoveItem(p1);

            Console.WriteLine("Products list:");
            products.GetAllItems();
            
            Console.Write("Products in this index:");
            Console.WriteLine(products.FindByIndex(1));

            Inventory<User> users = new Inventory<User>();
            users.AddItem(new User { Username = "Alice", Age = 30 });
            users.AddItem(new User { Username = "Bob", Age = 25 });
            users.AddItem(new User { Username = "Charlie", Age = 35 });

            Console.WriteLine("All of the users:");
            users.GetAllItems();

            Console.Write("User in this index:");
            Console.WriteLine(users.FindByIndex(1));
        }
    }
}
