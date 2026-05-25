namespace NeonHarbor.Core.Inventory;

public sealed class InventoryOperationResult
{
    private InventoryOperationResult(bool succeeded, int quantityMoved, string? error)
    {
        Succeeded = succeeded;
        QuantityMoved = quantityMoved;
        Error = error;
    }

    public bool Succeeded { get; }

    public int QuantityMoved { get; }

    public string? Error { get; }

    public static InventoryOperationResult Success(int quantityMoved)
    {
        return new InventoryOperationResult(true, quantityMoved, null);
    }

    public static InventoryOperationResult Failure(string error)
    {
        return new InventoryOperationResult(false, 0, error);
    }
}
