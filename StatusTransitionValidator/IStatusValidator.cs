using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StatusTransitionValidator
{
    public interface IStatusValidator
    {
        bool CanTransition(Status currentStatus, Status newStatus, out string reason);
    }

}
