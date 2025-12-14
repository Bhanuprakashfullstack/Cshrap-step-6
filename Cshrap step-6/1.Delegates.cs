using System;
using System.Collections.Generic;
using System.Diagnostics.SymbolStore;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


/* what is Delicates 
 * it takes the responsibility to call the methods
 * delegate is a type safe function pointer
 * it holds the reference of the method
 * any method can be called by using delegate
 * any method can be passed as a parameter to another method using delegate
 * 
 */

namespace delegateconcept
{

    public delegate void kitchen(string abc); // delegate declaration

    public delegate string studentName(string name);

    public delegate void cook(string order);

    public delegate String chef(string name);
    class restaurant
    {
        //<access modifer> class <class name>
        //<access modifer> returntype <method name>(parameters)
        //<access modifer> void <method name>(parameters)

        //static and non static claess


        public static void maincourse(string order)
        {
            Console.WriteLine($"This is the main course ");
            Console.WriteLine(order);
        }

        public void dessert(string order)
        {
            Console.WriteLine("\nThis is the dessert");
            Console.WriteLine(order);
        }


        public static void colddrink(string order)
        {
            Console.WriteLine("\nThis is the cold drink");
            Console.WriteLine(order);
        }

        public string sayhello(string name)
        {
            return "hello " + name;
        }


        public string welocome(string name)
        {
            return "welcome " + name;
        }

      



        class customer
        {
            static void Main()
            {
                restaurant r = new restaurant();
                //r.maincourse("chicken biryani");


                cook waiter;
                waiter=maincourse; // method assignment to delegate
                waiter("chicken biryani"); // invoking the method using delegate


                chef madan;
                madan = r.welocome;
                Console.WriteLine(madan("bhanu"));




                //studentName say;
                //say = r.sayhello;
                //Console.WriteLine(say("bhanu"));









                //// creating the object of delegate
                //kitchen waiter;
                //waiter = r.maincourse; // method assignment to delegate
                //waiter("chicken biryani"); // invoking the method using delegate

                //waiter = r.dessert; // method assignment to delegate
                //waiter("gulab jamun"); // invoking the method using delegate

                //waiter = colddrink; // method assignment to delegate
                //waiter("lemon soda"); // invoking the method using delegate




                ////waiter = r.sayhello;
                ////Console.WriteLine(waiter("bhanu")); // invoking the method using delegate


                //studentName say;
                //say = r.sayhello;
                //Console.WriteLine(say("bhanu"));















                //kitchen waiter = new kitchen(restaurant.colddrink); // method assignment to delegate
                //waiter("lemon soda"); // invoking the method using delegate

                ////waiter = r.sayhello;
                ////waiter("bhanu"); // invoking the method using delegate


                //kitchen say=new kitchen(r.sayhello);
                //say("bhanu");
            }
        }
    }
}
