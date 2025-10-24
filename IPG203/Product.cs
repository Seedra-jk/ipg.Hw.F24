using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

public class Product : BaseEntity
{
    private int stock;
    private double price;

    public delegate void StockEmptyHandler(string productName);
    public event StockEmptyHandler OnStockEmpty;

    public int Stock
    {
        get { return stock; }
        set
        {
            stock = value;
            if (stock <= 0 && OnStockEmpty != null)
            {
                OnStockEmpty(Name);
            }
        }
    }

    public double Price
    {
        get { return price; }
        set { price = value; }
    }

    public Product(int id, string name, int stock, double price) : base(id, name)
    {
        this.stock = stock;
        this.price = price;
    }

    public override void ShowInfo()
    {
        Console.WriteLine($"[Product] ID: {Id}, Name: {Name}, Stock: {Stock}, Price: {Price}");
    }

    public override double GetTotal(int qty)
    {
        return price * qty;
    }
}