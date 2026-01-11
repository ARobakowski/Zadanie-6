using System;

namespace Zadanie_6
{
    public class Program
    {
        public static void Main(string[] args)
        {
            IBeverage order = new SimpleCoffee();
            order = new MilkDecorator(order);
            order = new SugarDecorator(order);

            Console.WriteLine($"Twoje zamówienie: {order.GetDescription()}");
            Console.WriteLine($"Do zapłaty: {order.GetCost():C}");
        }
    }
}
