using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StatusTransitionValidator
{
    public interface IState
    {
        Status Name { get; }
        bool CanTransitionTo(Status newStatus, out string reason);
    }

}
