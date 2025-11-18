using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StatusTransitionValidator
{
    public interface IState
    {
        string Name { get; }
        bool CanTransitionTo(string newStatus, out string reason);
    }

}
