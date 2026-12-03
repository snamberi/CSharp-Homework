using System;
using System.Collections.Generic;
using System.Text;

class Program
{
    static void Main()
    {
        Console.OutputEncoding = Encoding.UTF8;
        Playlist<Track> playlist = new Playlist<Track>();

        playlist.Add(new Song("No One Noticed", 236, "The Marias"));
        playlist.Add(new Song("Still Here", 165, "Midnight Avenue"));
        playlist.Add(new Song("Blue Horizon", 172, "Northline"));
        playlist.Add(new Podcast("Learning C#", 900, "Alex"));
        playlist.Add(new Podcast("Daily Basketball", 120, "David"));

        Console.WriteLine("My Playlist:");
        playlist.PlayAll(PlayTrack);

        Console.WriteLine("\nShort tracks (under 180 seconds):");
        List<Track> shortTracks = playlist.Find(IsShort);

        foreach (Track track in shortTracks)
            PlayTrack(track);

        int total = playlist.Sum(GetDuration);
        Console.WriteLine($"\nჯამური ხანგრძლივობა: {total / 60} წუთი {total % 60} წამი");
    }

    static void PlayTrack(Track track)
    {
        Console.WriteLine($"{track.GetInfo()} - {track.Duration / 60}:{track.Duration % 60:D2}");
    }

    static bool IsShort(Track track)
    {
        return track.Duration < 180;
    }

    static int GetDuration(Track track)
    {
        return track.Duration;
    }
}
