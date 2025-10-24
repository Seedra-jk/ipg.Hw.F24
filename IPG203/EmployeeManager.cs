using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


public class EmployeeManager
{
    private static Employee[] employees = new Employee[10];
    private static int count = 0;
    private static int nextId = 1;

    public static int TotalEmployees => count;

    public static Employee AddEmployee(string name, bool active)
    {
        if (!Validator.IsValidName(name))
        {
            Console.WriteLine("Error: Invalid employee name.");
            return null;
        }
        if (count >= 10)
        {
            Console.WriteLine("Error: Employee list is full.");
            return null;
        }

        Employee e = new Employee(nextId, name, active);
        employees[count] = e;
        count++;
        nextId++;
        return e;
    }

    public static Employee GetActiveEmployee(int id)
    {
        for (int i = 0; i < count; i++)
            if (employees[i] != null && employees[i].Id == id && employees[i].IsActive)
                return employees[i];
        return null;
    }

    public static void DisplayAll()
    {
        if (count == 0)
        {
            Console.WriteLine("No employees available.");
            return;
        }

        Console.WriteLine("\n--- Employees ---");
        for (int i = 0; i < count; i++)
            employees[i]?.ShowInfo();
    }
}
