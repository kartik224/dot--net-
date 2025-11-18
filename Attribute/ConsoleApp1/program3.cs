using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1
{
    internal class program3
    {
        [AttributeUsage(AttributeTargets.Method, Inherited = false)]   
        public class MyCustomAttribute : Attribute
        {
            public string DeveloperName { get; }

            public Double Version { get; }
            public MyCustomAttribute(string developerName, Double version)
            {
                DeveloperName = developerName;
                Version = version;
            }
        }
        [MyCustom("kartik", 1.0)]
        public void SampleMethod()
        {
            Console.WriteLine("This method has a custom attribute.");
        }
        static void Main(string[] args)
        {
            program3 p = new program3();
            p.SampleMethod();
        }



    }
}
