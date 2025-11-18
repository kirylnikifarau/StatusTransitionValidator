using System;

namespace StatusTransitionValidator.States
{
    public class CompletedState : IState
    {
        public Status Name => Status.Completed;

        public bool CanTransitionTo(Status newStatus, out string reason)
        {
            reason = $"Переходы из конечного статуса '{Name}' запрещены.";
            return false;
        }
    }
}