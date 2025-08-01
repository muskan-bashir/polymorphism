using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace polymorphism
{
    internal class Child:mo_parent
    { public void asset_cycle()
        {
            Console.WriteLine("i have a cycle ");

        }
        public override void asset_home()
        {
            Console.WriteLine(" i have green home");
        }
        public override void asset_business()
        {
            Console.WriteLine("i have a shopping mall");
        }


        }
    }


