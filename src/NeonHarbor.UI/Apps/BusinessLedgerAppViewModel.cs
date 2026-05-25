namespace NeonHarbor.UI.Apps;

public sealed class BusinessLedgerAppViewModel
{
    private readonly IBusinessLedgerService _service;

    public BusinessLedgerAppViewModel(IBusinessLedgerService service)
    {
        _service = service;
        Refresh();
    }

    public IReadOnlyList<BusinessLedgerStatusRow> Businesses { get; private set; } = Array.Empty<BusinessLedgerStatusRow>();

    public int TotalProcessing => Businesses.Sum(business => business.ProcessingAmount);

    public int TotalReady => Businesses.Sum(business => business.ReadyAmount);

    public void Refresh()
    {
        Businesses = _service.GetBusinesses()
            .OrderBy(business => business.DistrictId, StringComparer.Ordinal)
            .ThenBy(business => business.DisplayName, StringComparer.Ordinal)
            .Select(BusinessLedgerStatusRow.From)
            .ToArray();
    }
}

public sealed record BusinessLedgerStatusRow(
    string BusinessId,
    string DisplayName,
    string DistrictId,
    BusinessLedgerState State,
    string StatusText,
    int ProcessingAmount,
    int ReadyAmount,
    int Capacity,
    int MinutesRemaining)
{
    public static BusinessLedgerStatusRow From(BusinessLedgerRow row)
    {
        string status = row.State switch
        {
            BusinessLedgerState.Idle => row.Capacity > 0 ? $"Idle - capacity {row.Capacity}" : "Idle",
            BusinessLedgerState.Processing => $"Processing {row.ProcessingAmount} - {row.MinutesRemaining}m remaining",
            BusinessLedgerState.ReadyToCollect => $"Ready to collect {row.ReadyAmount}",
            BusinessLedgerState.Blocked => "Blocked",
            _ => row.State.ToString()
        };

        return new BusinessLedgerStatusRow(
            row.BusinessId,
            row.DisplayName,
            row.DistrictId,
            row.State,
            status,
            row.ProcessingAmount,
            row.ReadyAmount,
            row.Capacity,
            row.MinutesRemaining);
    }
}
