using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Danish salary calculation
            decimal monthlySalary = 45000.00m; // m = decimal literal
            decimal taxRate = 0.37m;
            decimal tax = monthlySalary * taxRate;
            decimal netSalary = monthlySalary - taxRate;

            Console.WriteLine($"Gross: {monthlySalary} DKK");
            Console.WriteLine($"Tax: {tax} DKK");
            Console.WriteLine($"NetSalary: {netSalary} DKK");
            
        }
    }
}
