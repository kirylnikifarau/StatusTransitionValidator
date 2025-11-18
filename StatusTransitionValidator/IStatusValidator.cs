using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StatusTransitionValidator
{
    public interface IStatusValidator
    {
        bool CanTransition(string currentStatus, string newStatus, out string reason);
    }

}
