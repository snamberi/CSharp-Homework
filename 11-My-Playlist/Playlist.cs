using System;
using System.Collections.Generic;

public class Playlist<T> where T : Track
{
    private readonly List<T> tracks = new List<T>();

    public void Add(T track)
    {
        tracks.Add(track);
    }

    public void PlayAll(Action<T> player)
    {
        foreach (T track in tracks)
            player(track);
    }

    public List<T> Find(Predicate<T> condition)
    {
        List<T> result = new List<T>();

        foreach (T track in tracks)
        {
            if (condition(track))
                result.Add(track);
        }

        return result;
    }

    public int Sum(Func<T, int> selector)
    {
        int total = 0;

        foreach (T track in tracks)
            total += selector(track);

        return total;
    }
}
