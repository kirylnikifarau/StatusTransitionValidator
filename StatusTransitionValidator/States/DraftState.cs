using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StatusTransitionValidator.States
{
    public class DraftState : IState
    {
        public string Name => "Черновик";

        public bool CanTransitionTo(string newStatus, out string reason)
        {
            if (newStatus == "Ожидание")
            {
                reason = $"Переход из статуса '{Name}' в статус '{newStatus}' запрещен.";
                return false;
            }

            reason = "";
            return true; 
        }
    }
}
