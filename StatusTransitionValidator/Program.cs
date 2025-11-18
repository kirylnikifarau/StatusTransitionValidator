using System;

namespace StatusTransitionValidator
{
    class Program
    {
        static void Main(string[] args)
        {
            var validator = new StateStatusValidator();
            var workOrder = new WorkOrder(Status.Draft, validator);

            if (!workOrder.TryChangeStatus(Status.Waiting, out string reason))
            {
                Console.WriteLine(reason);
            }

            if (!workOrder.TryChangeStatus(Status.InProgress, out string reason1))
            {
                Console.WriteLine(reason1);
            }

            Console.WriteLine($"Текущий статус: {workOrder.CurrentStatus}");

            Console.ReadKey();
        }
    }
}
