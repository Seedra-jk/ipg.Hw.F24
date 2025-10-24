using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;



public class Sale : BaseEntity
{
    private int productId;
    private int employeeId;
    private int quantity;
    private double total;

    public int ProductId => productId;
    public int EmployeeId => employeeId;
    public int Quantity => quantity;
    public double Total => total;

    public Sale(int id, string name, int prodId, int empId, int qty, double total) : base(id, name)
    {
        productId = prodId;
        employeeId = empId;
        quantity = qty;
        this.total = total;
    }

    public override void ShowInfo()
    {
        Console.WriteLine($"[Sale] ID: {Id}, Product: {Name}, Qty: {Quantity}, Total: {Total}, By Employee ID: {EmployeeId}");
    }

    public override double GetTotal(int qty) => total;
}
