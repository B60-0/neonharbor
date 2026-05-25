using System;

namespace NeonHarbor.Core.Networking;

public sealed class HostStateContract
{
    public HostStateContract(
        string domainId,
        NetworkAuthorityMode authorityMode,
        NetworkMutationPolicy mutationPolicy,
        string snapshotId,
        string dedupeKey,
        string conflictRule,
        string saveSectionId)
    {
        if (string.IsNullOrWhiteSpace(domainId))
        {
            throw new ArgumentException("Domain ID is required.", nameof(domainId));
        }

        if (string.IsNullOrWhiteSpace(snapshotId))
        {
            throw new ArgumentException("Snapshot ID is required.", nameof(snapshotId));
        }

        if (string.IsNullOrWhiteSpace(dedupeKey))
        {
            throw new ArgumentException("Dedupe key is required.", nameof(dedupeKey));
        }

        if (string.IsNullOrWhiteSpace(conflictRule))
        {
            throw new ArgumentException("Conflict rule is required.", nameof(conflictRule));
        }

        if (string.IsNullOrWhiteSpace(saveSectionId))
        {
            throw new ArgumentException("Save section ID is required.", nameof(saveSectionId));
        }

        DomainId = domainId;
        AuthorityMode = authorityMode;
        MutationPolicy = mutationPolicy;
        SnapshotId = snapshotId;
        DedupeKey = dedupeKey;
        ConflictRule = conflictRule;
        SaveSectionId = saveSectionId;
    }

    public int SchemaVersion { get; init; } = 1;

    public string DomainId { get; }

    public NetworkAuthorityMode AuthorityMode { get; }

    public NetworkMutationPolicy MutationPolicy { get; }

    public string SnapshotId { get; }

    public string DedupeKey { get; }

    public string ConflictRule { get; }

    public string SaveSectionId { get; }
}

public sealed class DeterministicOwnershipRule
{
    public DeterministicOwnershipRule(
        string domainId,
        string entityId,
        string authoritativePeerId,
        string? interactionOwnerPeerId,
        long acquiredHostSequence)
    {
        if (string.IsNullOrWhiteSpace(domainId))
        {
            throw new ArgumentException("Domain ID is required.", nameof(domainId));
        }

        if (string.IsNullOrWhiteSpace(entityId))
        {
            throw new ArgumentException("Entity ID is required.", nameof(entityId));
        }

        if (string.IsNullOrWhiteSpace(authoritativePeerId))
        {
            throw new ArgumentException("Authoritative peer ID is required.", nameof(authoritativePeerId));
        }

        if (acquiredHostSequence < 0L)
        {
            throw new ArgumentOutOfRangeException(nameof(acquiredHostSequence));
        }

        DomainId = domainId;
        EntityId = entityId;
        AuthoritativePeerId = authoritativePeerId;
        InteractionOwnerPeerId = interactionOwnerPeerId;
        AcquiredHostSequence = acquiredHostSequence;
    }

    public string DomainId { get; }

    public string EntityId { get; }

    public string AuthoritativePeerId { get; }

    public string? InteractionOwnerPeerId { get; }

    public long AcquiredHostSequence { get; }
}
