namespace NeonHarbor.Gameplay.Rivals
{
    public sealed class RivalDebugCommandDescriptor
    {
        public RivalDebugCommandDescriptor(string name, string usage, string summary)
        {
            Name = name;
            Usage = usage;
            Summary = summary;
        }

        public string Name { get; private set; }

        public string Usage { get; private set; }

        public string Summary { get; private set; }
    }
}
