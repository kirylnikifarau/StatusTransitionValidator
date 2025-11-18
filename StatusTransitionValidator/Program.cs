using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StatusTransitionValidator
{
    class Program
    {
        static void Main(string[] args)
        {
            var validator = new StateStatusValidator();
            var workOrder = new WorkOrder("Черновик", validator);

            if (!workOrder.TryChangeStatus("Ожидание", out string reason))
            {
                Console.WriteLine(reason);
            }

            if (!workOrder.TryChangeStatus("Завершен", out string reason1))
            {
                Console.WriteLine(reason1);
            }

            Console.WriteLine(workOrder.CurrentStatus);

            Console.ReadKey();
        }
    }
}
