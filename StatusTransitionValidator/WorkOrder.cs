using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StatusTransitionValidator
{
    public class WorkOrder
    {
        public string CurrentStatus { get; private set; }

        private readonly IStatusValidator _validator;

        public WorkOrder(string initialStatus, IStatusValidator validator)
        {
            CurrentStatus = initialStatus;
            _validator = validator;
        }

        public bool TryChangeStatus(string newStatus, out string reason)
        {
            if (_validator.CanTransition(CurrentStatus, newStatus, out reason))
            {
                CurrentStatus = newStatus;
                return true;
            }

            return false;
        }
    }

}
