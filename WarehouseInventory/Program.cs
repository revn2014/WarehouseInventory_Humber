using System;
using System.Collections;
using System.Security.Principal;
namespace WarehouseInventory
{
    
    
    //Changed class to a record
    public record Product
    {
        public required string Name { get; init; }
        public required string Type { get; init; }
        public decimal Price { get; set; }
        public int Quantity {  get; set; }

        public Product() { }

        public Product(string name, string type, decimal price, int quantity)
        {
            Name = name;
            Type = type; 
            Price = price;
            Quantity = quantity;
        }
    }

    //public class ProductClass
    //{
    //    public string name;
    //    public string type;
    //    public double price;
    //    public int qty;
    //    public ProductClass(string n, string t, double p, int q)
    //    {
    //        name = n;
    //        type = t;
    //        price = p;
    //        qty = q;
    //    }
    //}

    //Using an interface to enforce certain behavior like being able to add items and check qunatity.
    public interface IInventoryManager
    {
        void AddItems(Product product);
        int FilterByType(string type);
        void CheckQuantity();
        void GetTypes();
        bool ValidateUserChoice(string type);
    }
    public class InventoryManager: IInventoryManager
    {
        

        private List<Product> products = new List<Product>(); //Changed ArrayList to List<Product>


        public void AddItems(Product product)
        {
            products.Add(product);
        }

        

        public int FilterByType(string type) => products.Count(p => p.Type.Trim().ToUpper() == type.Trim().ToUpper());

        public void GetTypes()
        {
            var uniqueTypes = products
                .Select(p => p.Type)
                .Distinct();

            foreach (var type in uniqueTypes) 
            {
                Console.Write($"{type} ");

            }
        }

        public void CheckQuantity()
        {
            foreach (Product product in products)
            {
                if (product.Quantity < 10)
                {
                    Console.WriteLine($"Low!!!: {product.Name} quantity is {product.Quantity}");
                }
            }
        }

        public bool ValidateUserChoice(string type)
        {
            if(string.IsNullOrWhiteSpace(type) || !products.Any(p => p.Type.Trim().ToUpper() == type.Trim().ToUpper()))
            {
                return false;
            }
            return true;
        }
    } 
    
    public class Program
    {
        public static void Main()
        {
            InventoryManager inv = new InventoryManager();
            
            inv.AddItems(new Product {Name= "Milk",Type= "Food", Price= 5.0m, Quantity = 8 });
            inv.AddItems(new Product { Name = "Laptop", Type = "Elec", Price = 900.0m, Quantity = 2 });
            inv.AddItems(new Product { Name = "Mouse", Type = "Elec", Price = 20.0m, Quantity = 40 });

            Console.WriteLine("Please select a type to check the number of different types of product.");
            Console.Write($"Please select from: ");
            inv.GetTypes();

            
            
            while(true)
            {
                string? userChoice = Console.ReadLine();
                if (inv.ValidateUserChoice(userChoice))
                {
                    Console.WriteLine($"Number of products of {userChoice}: {inv.FilterByType(userChoice)}");
                    break;
                }
                else
                {
                    Console.WriteLine("Choose a valid type.");
                }
            }
            
            
                       
            inv.CheckQuantity();
        }
    }

    
}
