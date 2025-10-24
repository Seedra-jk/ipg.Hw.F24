using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


public class ItemProcessor
{
    private static BaseEntity[] items = new BaseEntity[10];
    private static int count = 0;

    public static void AddItem(BaseEntity item)
    {
        if (item == null) return;
        if (count < 10)
        {
            items[count] = item;
            count++;
        }
    }

    public static void ProcessAll()
    {
        if (count == 0)
        {
            Console.WriteLine("No items to process.");
            return;
        }

        Console.WriteLine("\n=== Polymorphism Demo ===");
        for (int i = 0; i < count; i++)
        {
            if (items[i] != null)
                items[i].ShowInfo();
        }
    }
}