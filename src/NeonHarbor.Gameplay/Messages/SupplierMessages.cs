using System.Collections.Generic;
using NeonHarbor.Core;
using NeonHarbor.Core.Contracts;
using NeonHarbor.Gameplay.Suppliers;

namespace NeonHarbor.Gameplay.Messages;

public sealed record SupplierOrderMessageCommand(
    StableId SupplierId,
    IReadOnlyList<SupplierOrderLine> Lines);

public sealed record SupplierMessage(
    StableId MessageId,
    StableId SupplierId,
    string Subject,
    string Body,
    GameTimestamp SentAt);

public sealed class SupplierMessageService
{
    private readonly SupplierSystem supplierSystem;
    private readonly List<SupplierMessage> inbox = new();
    private int nextMessageNumber = 1;

    public SupplierMessageService(SupplierSystem supplierSystem)
    {
        this.supplierSystem = supplierSystem;
    }

    public IReadOnlyList<SupplierMessage> Inbox => inbox;

    public SupplierOrderResult SendOrder(SupplierOrderMessageCommand command, GameTimestamp now)
    {
        SupplierOrderResult result = supplierSystem.SubmitDeadDropOrder(command.SupplierId, command.Lines, now);
        string subject = result.Accepted ? "Order accepted" : "Order unavailable";
        string body = result.Accepted
            ? $"Drop will be ready at day {result.Order!.ReadyAt.Day}, minute {result.Order.ReadyAt.MinuteOfDay}."
            : result.FailureReason ?? "Order could not be accepted.";

        inbox.Add(new SupplierMessage(
            new StableId($"message.supplier.{nextMessageNumber++}"),
            command.SupplierId,
            subject,
            body,
            now));

        return result;
    }
}
