using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Zadanie_6
{
    public abstract class BeverageDecorator : IBeverage
    {
        protected readonly IBeverage _beverage;

        protected BeverageDecorator(IBeverage beverage)
        {
            _beverage = beverage;
        }

        public virtual string GetDescription() => _beverage.GetDescription();
        public virtual double GetCost() => _beverage.GetCost();
    }
}
