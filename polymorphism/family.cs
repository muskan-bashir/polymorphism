using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace polymorphism
{
    internal class family : name
    {
        public override void muskan()


        {
            Console.WriteLine("i am muskaan father, she is my daughter");



        } }
    class mother : name
    {
        public override void muskan()
        {
            Console.WriteLine("i am muskaan mother, she is my daughter");
        } }
        class sister : name
        {
            public override void muskan()
            {
                Console.WriteLine("i am muskan sister ");


            }
        }
                class brother : name
                {
                    public override void muskan()
                    {
                        Console.WriteLine("i am his brother");
                    }



                }
            }
        
    


