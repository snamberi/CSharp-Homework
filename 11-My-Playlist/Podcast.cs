public class Podcast : Track
{
    public string Host { get; }

    public Podcast(string title, int duration, string host)
        : base(title, duration)
    {
        Host = host;
    }

    public override string GetInfo()
    {
        return $"{Title} (წამყვანი: {Host})";
    }
}
