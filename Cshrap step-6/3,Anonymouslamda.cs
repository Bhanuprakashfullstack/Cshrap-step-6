using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace delegatelamdaconcept
{

    delegate void restaurant(string taskdetails);
    delegate int calculator(int a, int b);
    delegate string OrderPreparation(string order);


    class cal
    {
       public calculator add = (int a, int b) =>
        {
            return a + b;
        };



       public OrderPreparation order = (string order) =>
        {
            return $"Main Course Chef is preparing: {order}";
        };

    }
    class Anonymouslamda
    {
        static void Main()
        {
            restaurant takeorder =  (string taskdetails)=>
            {
                Console.WriteLine("Order received for: " + taskdetails);
            };

            restaurant prepareorder =  (string taskdetails)=>
            {
                Console.WriteLine("Preparing order: " + taskdetails);
            };

            restaurant deliverorder =  (string taskdetails)=>
            {
                Console.WriteLine("Delivering order: " + taskdetails);
            };
            takeorder("Pizza");
            prepareorder("Pizza");
            deliverorder("Pizza");

           cal calculator = new cal();
              int result = calculator.add(5, 10);
            Console.WriteLine("The sum is: " + result);


            cal OrderPreparation = new cal();
            string preparationDetails = OrderPreparation.order("Pasta");
            Console.WriteLine(preparationDetails);


        }


    }
}
