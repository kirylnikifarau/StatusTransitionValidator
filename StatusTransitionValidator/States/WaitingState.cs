using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StatusTransitionValidator.States
{
    public class WaitingState : IState
    {
        public string Name => "Ожидание";

        public bool CanTransitionTo(string newStatus, out string reason)
        {
            reason = "";
            return true;
        }
    }

}
