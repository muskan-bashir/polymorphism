 using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace polymorphism
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // polymorphism____concept of oops by which we can have multiple usage of 
            //one fxn at many places
            //how to achieve it by method overloading and overriding
            //




            //constructor : special type of function whose name is same as class 
            //and runs automatically when class is instantaited no external calling 
            //needed.. it shouls have same name as class and should not have a return 
            //type....
            //overloading ol = new overloading();
           // ol.abc();
          //  ol.abc("muskaan");
          //mo_parent pa = new mo_parent();
           /// pa.asset_home();
          // pa.asset_business();
          //  Console.WriteLine("-----------------------------");
          //Child c = new Child();
           // c.asset_cycle();
           /// c.asset_home();
          //  c.asset_business();
            demo demo = new demo();
            family fe= new family();
            fe.muskan();
            mother m = new mother();
            m.muskan();
            sister s = new sister();
            s.muskan();
            brother b = new brother();
            b.muskan();




            
        }
    }
}
