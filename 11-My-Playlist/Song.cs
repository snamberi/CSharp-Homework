public class Song : Track
{
    public string Artist { get; }

    public Song(string title, int duration, string artist)
        : base(title, duration)
    {
        Artist = artist;
    }

    public override string GetInfo()
    {
        return $"{Artist} - {Title}";
    }
}
