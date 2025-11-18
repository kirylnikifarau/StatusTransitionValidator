using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StatusTransitionValidator.States
{
    public class InProgressState : IState
    {
        public string Name => "Выполняется";

        public bool CanTransitionTo(string newStatus, out string reason)
        {
            if (newStatus == "Завершен" || newStatus == "Проверено")
            {
                reason = "";
                return true;
            }

            reason = $"Переход из статуса '{Name}' в статус '{newStatus}' запрещен.";
            return false;
        }
    }
}
