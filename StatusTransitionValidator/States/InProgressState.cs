using System;

namespace StatusTransitionValidator.States
{
    public class InProgressState : IState
    {
        public Status Name => Status.InProgress;

        public bool CanTransitionTo(Status newStatus, out string reason)
        {
            if (newStatus == Status.Checked || newStatus == Status.Completed || newStatus == Status.Waiting)
            {
                reason = "";
                return true;
            }

            reason = $"Из статуса '{Name}' нельзя перейти в '{newStatus}'.";
            return false;
        }
    }
}