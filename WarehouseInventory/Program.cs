using System;
using System.Collections;
using System.Security.Principal;
namespace WarehouseInventory
{
    public class ProductClass
    {
        public string name;
        public string type;
        public double price;
        public int qty;
        public ProductClass(string n, string t, double p, int q)
        {
            name = n;
            type = t;
            price = p;
            qty = q;
        }
    }
    public class InventoryManager
    {
        public ArrayList items = new ArrayList();
        public void AddItem(object x)
        {
            items.Add(x);
        }
        public ArrayList GetItems()
        {
            return items;
        }
        public int filterByType(string t)
        {
            int c = 0;
            foreach (var i in items)
            {
                ProductClass pr = (ProductClass)i;
                if (pr.type == t)
                {
                    c++;
                }
            }
            return c;
        }
        public void CheckQty()
        {
            foreach (var i in items)
            {
                ProductClass p = (ProductClass)i;
                if (p.qty < 10)
                {
                    Console.WriteLine("LOW!!!: " + p.name + " q=" + p.qty);
                }
            }
        }
    }
    public class Program
    {
        public static void Main()
        {
            InventoryManager inv = new InventoryManager();
            inv.AddItem(new ProductClass("Milk", "Food", 5.0, 8));
            inv.AddItem(new ProductClass("Laptop", "Elec", 900.0, 2));
            inv.AddItem(new ProductClass("Mouse", "Elec", 20.0, 40));
            Console.WriteLine(inv.filterByType("Elec"));
            inv.CheckQty();
        }
    }

    
}
