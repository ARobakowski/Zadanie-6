using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Zadanie_6
{
    public class SimpleCoffee : IBeverage
    {
        public string GetDescription() => "Kawa czarna";
        public double GetCost() => 10.0;
    }
}
