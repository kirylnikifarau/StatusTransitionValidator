using StatusTransitionValidator;

public class WorkOrder
{
    public Status CurrentStatus { get; private set; }
    private readonly IStatusValidator _validator;

    public WorkOrder(Status initialStatus, IStatusValidator validator)
    {
        CurrentStatus = initialStatus;
        _validator = validator;
    }

    public bool TryChangeStatus(Status newStatus, out string reason)
    {
        if (_validator.CanTransition(CurrentStatus, newStatus, out reason))
        {
            CurrentStatus = newStatus;
            return true;
        }

        return false;
    }
}
