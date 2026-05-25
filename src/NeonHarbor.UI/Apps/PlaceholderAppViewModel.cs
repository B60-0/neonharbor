using NeonHarbor.Core.Contracts;

namespace NeonHarbor.UI.Apps;

public sealed record PlaceholderAppViewModel(StableId AppId, string DisplayName, string EmptyStateText);
