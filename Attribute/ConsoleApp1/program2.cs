using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1
{
    internal class program2
    {
        [Obsolete("This method is obsolete. Use NewMethod instead.")]
        public void OldMethod()
        {
            Console.WriteLine("This is the old method.");
        }
        public void NewMethod()
        {
            Console.WriteLine("This is the new method.");
        }
        static void Main(string[] args)
        {
            program2 p = new program2();
            p.OldMethod();
            p.NewMethod();
        }

    }
}
