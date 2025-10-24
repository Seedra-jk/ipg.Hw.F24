using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


public class SaleManager
{
    private static Sale[] sales = new Sale[20];
    private static int count = 0;
    private static int nextId = 1;
    private static double totalRevenue = 0;

    public static double TotalRevenue => totalRevenue;

    public static Sale RecordSale(int productId, int employeeId, int qty)
    {
        Product p = ProductManager.GetProductById(productId);
        Employee e = EmployeeManager.GetActiveEmployee(employeeId);

        if (p == null)
        {
            Console.WriteLine("Error: Product not found.");
            return null;
        }
        if (e == null)
        {
            Console.WriteLine("Error: Employee not active or not found.");
            return null;
        }
        if (qty <= 0 || qty > p.Stock)
        {
            Console.WriteLine("Error: Invalid quantity.");
            return null;
        }

        double total = p.GetTotal(qty);
        p.Stock -= qty;

        Sale s = new Sale(nextId, p.Name, productId, employeeId, qty, total);
        sales[count] = s;
        count++;
        nextId++;
        totalRevenue += total;
        return s;
    }

    public static void DisplayAllSales()
    {
        if (count == 0)
        {
            Console.WriteLine("No sales recorded.");
            return;
        }

        Console.WriteLine("\n--- Sales ---");
        for (int i = 0; i < count; i++)
            sales[i]?.ShowInfo();

        Console.WriteLine($"Total Revenue: {totalRevenue}");
    }
}
