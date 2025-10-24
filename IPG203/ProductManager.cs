using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


public class ProductManager
{
    private static Product[] products = new Product[10];
    private static int count = 0;
    private static int nextId = 1;

    public static int TotalProducts => count;

    public static Product AddProduct(string name, int stock, double price)
    {
        if (!Validator.IsValidName(name))
        {
            Console.WriteLine("Error: Invalid product name.");
            return null;
        }
        if (count >= 10)
        {
            Console.WriteLine("Error: Product list is full.");
            return null;
        }

        Product p = new Product(nextId, name, stock, price);
        p.OnStockEmpty += HandleStockEmpty;
        products[count] = p;
        count++;
        nextId++;
        return p;
    }

    public static Product GetProductById(int id)
    {
        for (int i = 0; i < count; i++)
            if (products[i] != null && products[i].Id == id)
                return products[i];
        return null;
    }

    public static void DisplayAll()
    {
        if (count == 0)
        {
            Console.WriteLine("No products available.");
            return;
        }

        Console.WriteLine("\n--- Products ---");
        for (int i = 0; i < count; i++)
            products[i]?.ShowInfo();
    }

    public static void HandleStockEmpty(string name)
    {
        Console.WriteLine($"⚠️ Alert: Product '{name}' is out of stock!");
    }
}
