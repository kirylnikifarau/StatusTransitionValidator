using System;

namespace StatusTransitionValidator.States
{
    public class DraftState : IState
    {
        public Status Name => Status.Draft;

        public bool CanTransitionTo(Status newStatus, out string reason)
        {
            if (newStatus == Status.InProgress)
            {
                reason = "";
                return true;
            }

            reason = $"Из статуса '{Name}' можно перейти только в '{Status.InProgress}'.";
            return false;
        }
    }
}