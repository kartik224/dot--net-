using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1
{
    internal class Program
    {
        [Conditional("DEBUG")]
        private static void DebugOnlyMethod()
        {
            Console.WriteLine("This method is only included in DEBUG builds.");
        }
        static void Main(string[] args)
        {
            Console.WriteLine("Hello World!");
            DebugOnlyMethod();
            Console.WriteLine("Done");
        }
    }
}
