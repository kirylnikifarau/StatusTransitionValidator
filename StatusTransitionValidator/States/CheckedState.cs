using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StatusTransitionValidator.States
{
    public class CheckedState : IState
    {
        public string Name => "Проверено";

        public bool CanTransitionTo(string newStatus, out string reason)
        {
            if (newStatus == "Завершен")
            {
                reason = "";
                return true;
            }

            reason = "";
            return true;
        }
    }

}
