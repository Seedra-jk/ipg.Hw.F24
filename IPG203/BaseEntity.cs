using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
public abstract class BaseEntity : ISellable
{
    private int id;
    private string name;

    public int Id => id;
    public string Name
    {
        get { return name; }
        set { name = value; }
    }

    public BaseEntity(int id, string name)
    {
        this.id = id;
        this.name = name;
    }

    public abstract void ShowInfo();
    public abstract double GetTotal(int qty);
}