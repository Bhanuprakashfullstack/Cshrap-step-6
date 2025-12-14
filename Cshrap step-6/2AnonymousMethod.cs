using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace delegateconceptAnnonymousmethod
{
    delegate void restaurant(string taskdetails);
    class AnonymousMethod
    {
        static void Main()
        {
            restaurant  takeorder =  (string taskdetails)=>
            {
                Console.WriteLine("Order received for: " + taskdetails);
            };

            restaurant prepareorder = delegate (string taskdetails)
            {
                Console.WriteLine("Preparing order: " + taskdetails);
            };

            restaurant deliverorder = delegate (string taskdetails)
            {
                Console.WriteLine("Delivering order: " + taskdetails);
            };
            takeorder("Pizza");
            prepareorder("Pizza");
            //deliverorder("Pizza");
        }

    }
}
