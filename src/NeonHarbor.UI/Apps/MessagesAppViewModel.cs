namespace NeonHarbor.UI.Apps;

public sealed class MessagesAppViewModel : IDisposable
{
    private readonly IMessageFeedService _service;

    public MessagesAppViewModel(IMessageFeedService service)
    {
        _service = service;
        _service.MessagesChanged += Refresh;
        Refresh();
    }

    public IReadOnlyList<PhoneMessageSummary> Messages { get; private set; } = Array.Empty<PhoneMessageSummary>();

    public int UnreadCount => Messages.Count(message => message.IsUnread);

    public void Refresh()
    {
        Messages = _service.GetMessages()
            .OrderByDescending(message => message.ReceivedDay)
            .ThenByDescending(message => message.ReceivedMinuteOfDay)
            .ThenBy(message => message.Subject, StringComparer.Ordinal)
            .ToArray();
    }

    public void Dispose()
    {
        _service.MessagesChanged -= Refresh;
    }
}
