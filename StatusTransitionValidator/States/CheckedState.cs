using System;

namespace StatusTransitionValidator.States
{
    public class CheckedState : IState
    {
        public Status Name => Status.Checked;

        public bool CanTransitionTo(Status newStatus, out string reason)
        {
            if (newStatus == Status.Completed || newStatus == Status.InProgress)
            {
                reason = "";
                return true;
            }

            reason = $"Из статуса '{Name}' можно перейти только в '{Status.Completed}' или '{Status.InProgress}'.";
            return false;
        }
    }
}