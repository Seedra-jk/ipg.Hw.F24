using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


public class Employee : BaseEntity
{
    private bool isActive;

    public bool IsActive
    {
        get { return isActive; }
        set { isActive = value; }
    }

    public Employee(int id, string name, bool active) : base(id, name)
    {
        isActive = active;
    }

    public override void ShowInfo()
    {
        Console.WriteLine($"[Employee] ID: {Id}, Name: {Name}, Active: {IsActive}");
    }

    public override double GetTotal(int qty) => 0;
}
