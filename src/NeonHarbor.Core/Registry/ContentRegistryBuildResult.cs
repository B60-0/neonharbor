namespace NeonHarbor.Core.Registry;

public sealed class ContentRegistryBuildResult
{
    public ContentRegistryBuildResult(ContentRegistry? registry, ContentValidationLog log)
    {
        Registry = registry;
        Log = log;
    }

    public ContentRegistry? Registry { get; }
    public ContentValidationLog Log { get; }
    public bool IsValid => Registry != null && !Log.HasErrors;
}
