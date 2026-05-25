using NeonHarbor.Core.Contracts;

namespace NeonHarbor.UI.Phone;

public sealed record PhoneAppDefinition(
    StableId AppId,
    string DisplayName,
    string Description,
    int SortOrder,
    bool IsPlaceholder = false);
