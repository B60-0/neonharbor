namespace NeonHarbor.UI.Apps;

public sealed class BrokerBoardAppViewModel
{
    private readonly IBrokerBoardService _service;

    public BrokerBoardAppViewModel(IBrokerBoardService service)
    {
        _service = service;
        Refresh();
    }

    public IReadOnlyList<BrokerBoardRow> Brokers { get; private set; } = Array.Empty<BrokerBoardRow>();

    public string? LastError { get; private set; }

    public void Refresh()
    {
        Brokers = _service.GetBrokers()
            .OrderBy(broker => broker.DistrictId, StringComparer.Ordinal)
            .ThenBy(broker => broker.DisplayName, StringComparer.Ordinal)
            .ToArray();
    }

    public bool AssignCustomer(string brokerId, string customerId)
    {
        if (!_service.TryAssignCustomer(brokerId, customerId, out string? reason))
        {
            LastError = reason ?? "broker_assignment_failed";
            return false;
        }

        LastError = null;
        Refresh();
        return true;
    }
}
