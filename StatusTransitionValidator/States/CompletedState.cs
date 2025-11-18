using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StatusTransitionValidator.States
{
    public class CompletedState : IState
    {
        public string Name => "Завершен";

        public bool CanTransitionTo(string newStatus, out string reason)
        {
            if (newStatus == "Ожидание")
            {
                reason = "Нельзя перейти на Ожидание из статуса Завершен.";
                return false;
            }

            reason = "";
            return true;
        }
    }

}
