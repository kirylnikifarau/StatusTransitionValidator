using StatusTransitionValidator.States;
using System.Collections.Generic;

namespace StatusTransitionValidator
{
    public class StateStatusValidator : IStatusValidator
    {
        private readonly Dictionary<Status, IState> _states;

        public StateStatusValidator()
        {
            _states = new Dictionary<Status, IState>
            {
                { Status.Draft, new DraftState() },
                { Status.InProgress, new InProgressState() },
                { Status.Checked, new CheckedState() },
                { Status.Completed, new CompletedState() },
                { Status.Waiting, new WaitingState() }
            };
        }

        public bool CanTransition(Status currentStatus, Status newStatus, out string reason)
        {
            if (!_states.TryGetValue(currentStatus, out var state))
            {
                reason = $"Неизвестный статус: {currentStatus}";
                return false;
            }

            return state.CanTransitionTo(newStatus, out reason);
        }
    }
}
