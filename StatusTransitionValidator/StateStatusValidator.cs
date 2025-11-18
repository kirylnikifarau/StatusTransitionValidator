using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using StatusTransitionValidator.States;

namespace StatusTransitionValidator
{
    public class StateStatusValidator : IStatusValidator
    {
        private readonly Dictionary<string, IState> _states;

        public StateStatusValidator()
        {
            _states = new Dictionary<string, IState>
            {
                ["Черновик"] = new DraftState(),
                ["Выполняется"] = new InProgressState(),
                ["Проверено"] = new CheckedState(),
                ["Завершен"] = new CompletedState(),
                ["Ожидание"] = new WaitingState()
            };
        }

        public bool CanTransition(string currentStatus, string newStatus, out string reason)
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
