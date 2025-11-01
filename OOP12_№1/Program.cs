using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOP12__1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Сложение: 654 + 87 = " +  Calculator.Add(654, 87));
            Console.WriteLine("Вычитание: 89 - 57 = " + Calculator.Subtract(89, 57));
            Console.WriteLine("Умножение: 58 * 8 = " + Calculator.Multiply(58, 8));
            Console.WriteLine("Деление: 900 / 0 = " + Calculator.Divide(900, 0));
            Console.WriteLine("Деление: 222 / 12 = " + Calculator.Divide(222, 12));
            Console.ReadLine();
        }
    }
}
