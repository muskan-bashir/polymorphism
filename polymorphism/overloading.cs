using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace polymorphism
{
    internal class overloading
    {
        public void abc()
        {
            Console.WriteLine("hello f1");
        }
        public void abc(string name)
        {
            Console.WriteLine("hello f1"+name);
        }
    }
}
