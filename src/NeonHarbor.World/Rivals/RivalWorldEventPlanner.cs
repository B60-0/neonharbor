namespace NeonHarbor.World.Rivals;

public sealed class RivalWorldEventPlanner
{
    public RivalWorldEventMarker? TryCreateMarker(RivalWorldEventRequest request, IEnumerable<RivalSpawnAnchor> anchors)
    {
        if (request == null)
        {
            throw new ArgumentNullException(nameof(request));
        }

        if (anchors == null)
        {
            throw new ArgumentNullException(nameof(anchors));
        }

        RivalSpawnAnchor? anchor = anchors
            .Where(anchor => anchor.DistrictId == request.DistrictId && anchor.Supports(request.EventKind))
            .OrderBy(anchor => Score(anchor.AnchorId, request.Seed))
            .FirstOrDefault();

        if (anchor == null)
        {
            return null;
        }

        return new RivalWorldEventMarker(
            "rival_marker." + ToToken(request.EventId),
            request.EventId,
            request.EventKind,
            request.DistrictId,
            anchor.AnchorId,
            request.TargetId,
            anchor.X,
            anchor.Y,
            anchor.Z);
    }

    private static int Score(string value, int seed)
    {
        unchecked
        {
            int hash = seed == 0 ? 17 : seed;
            for (int index = 0; index < value.Length; index++)
            {
                hash = hash * 31 + value[index];
            }

            return hash == int.MinValue ? 0 : Math.Abs(hash);
        }
    }

    private static string ToToken(string value)
    {
        char[] chars = new char[value.Length];
        for (int index = 0; index < value.Length; index++)
        {
            char current = char.ToLowerInvariant(value[index]);
            chars[index] = current >= 'a' && current <= 'z' || current >= '0' && current <= '9' || current == '_' || current == '.' || current == '-'
                ? current
                : '_';
        }

        return new string(chars);
    }
}
