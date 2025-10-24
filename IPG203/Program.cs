using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;



namespace IPG203
{
    class Program
    {
        static void Main()
        {
            Console.WriteLine("=== Welcome to the Store Management System ===");

            while (true)
            {
                Console.WriteLine("\nSelect your role:");
                Console.WriteLine("1. Admin");
                Console.WriteLine("2. Employee");
                Console.WriteLine("0. Exit");

                string choice = Console.ReadLine();

                if (choice == "0") break;

                switch (choice)
                {
                    case "1":
                        AdminMenu();
                        break;
                    case "2":
                        EmployeeMenu();
                        break;
                    default:
                        Console.WriteLine("Invalid choice. Try again.");
                        break;
                }
            }

            Console.WriteLine("Goodbye!");
        }

        // ========== Admin Menu ==========
        static void AdminMenu()
        {
            while (true)
            {
                Console.WriteLine("\n--- Admin Menu ---");
                Console.WriteLine("1. Add Product");
                Console.WriteLine("2. View Products");
                Console.WriteLine("3. Add Employee");
                Console.WriteLine("4. View Employees");
                Console.WriteLine("0. Back");

                string choice = Console.ReadLine();
                if (choice == "0") break;

                switch (choice)
                {
                    case "1": AddProduct(); break;
                    case "2": ProductManager.DisplayAll(); break;
                    case "3": AddEmployee(); break;
                    case "4": EmployeeManager.DisplayAll(); break;
                    default: Console.WriteLine("Invalid choice."); break;
                }
            }
        }

        static void AddProduct()
        {
            Console.Write("Enter product name: ");
            string name = Console.ReadLine();
            Console.Write("Enter stock: ");
            int stock = int.Parse(Console.ReadLine());
            Console.Write("Enter price: ");
            double price = double.Parse(Console.ReadLine());

            ProductManager.AddProduct(name, stock, price);
        }

        static void AddEmployee()
        {
            Console.Write("Enter employee name: ");
            string name = Console.ReadLine();
            Console.Write("Is active? (y/n): ");
            bool active = Console.ReadLine().ToLower() == "y";

            EmployeeManager.AddEmployee(name, active);
        }

        // ========== Employee Menu ==========
        static void EmployeeMenu()
        {
            Console.Write("Enter your Employee ID: ");
            if (!int.TryParse(Console.ReadLine(), out int empId))
            {
                Console.WriteLine("Invalid ID.");
                return;
            }

            Employee e = EmployeeManager.GetActiveEmployee(empId);
            if (e == null)
            {
                Console.WriteLine("Employee not found or inactive.");
                return;
            }

            while (true)
            {
                Console.WriteLine($"\n--- Employee Menu ({e.Name}) ---");
                Console.WriteLine("1. View Products");
                Console.WriteLine("2. Record Sale");
                Console.WriteLine("3. View Sales");
                Console.WriteLine("0. Back");

                string choice = Console.ReadLine();
                if (choice == "0") break;

                switch (choice)
                {
                    case "1": ProductManager.DisplayAll(); break;
                    case "2": RecordSale(e.Id); break;
                    case "3": SaleManager.DisplayAllSales(); break;
                    default: Console.WriteLine("Invalid choice."); break;
                }
            }
        }

        static void RecordSale(int empId)
        {
            Console.Write("Enter Product ID: ");
            if (!int.TryParse(Console.ReadLine(), out int prodId))
            {
                Console.WriteLine("Invalid Product ID.");
                return;
            }

            Console.Write("Enter quantity: ");
            if (!int.TryParse(Console.ReadLine(), out int qty))
            {
                Console.WriteLine("Invalid quantity.");
                return;
            }

            Sale s = SaleManager.RecordSale(prodId, empId, qty);
            if (s != null)
                Console.WriteLine("Sale recorded successfully!");
        }

    }
}