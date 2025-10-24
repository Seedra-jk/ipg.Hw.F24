using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

public static class Validator
{
    public static bool IsValidName(string name)
    {
        if (string.IsNullOrEmpty(name)) return false;
        return name.Length >= 2;
    }
}
