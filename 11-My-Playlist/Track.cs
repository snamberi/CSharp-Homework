public abstract class Track
{
    public string Title { get; }
    public int Duration { get; }

    protected Track(string title, int duration)
    {
        Title = title;
        Duration = duration;
    }

    public abstract string GetInfo();
}
