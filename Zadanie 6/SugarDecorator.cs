using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Zadanie_6
{
    public class SugarDecorator : BeverageDecorator
    {
        public SugarDecorator(IBeverage beverage) : base(beverage) { }

        public override string GetDescription() => base.GetDescription() + ", Cukier";
        public override double GetCost() => base.GetCost() + 1.00;
    }
}
