using System;

namespace StatusTransitionValidator.States
{
    public class WaitingState : IState
    {
        public Status Name => Status.Waiting;

        public bool CanTransitionTo(Status newStatus, out string reason)
        {
            if (newStatus == Status.InProgress)
            {
                reason = "";
                return true;
            }

            reason = $"Из статуса '{Name}' можно вернуться только в '{Status.InProgress}'.";
            return false;
        }
    }
}