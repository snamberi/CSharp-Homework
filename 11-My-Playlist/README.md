# My Playlist

A console project demonstrating abstraction, inheritance, polymorphism, generic constraints and delegates.

Track is an abstract base class. Song and Podcast override GetInfo(). Playlist<T> uses List<T> with the constraint where T : Track.

Add stores tracks, PlayAll accepts Action<T>, Find accepts Predicate<T>, and Sum accepts Func<T, int>. Program uses named methods PlayTrack, IsShort and GetDuration.

Three songs and two podcasts are included as sample entries with illustrative durations. Playback is simulated by printing information, not playing audio. Total duration is 26 minutes 33 seconds.

Run with .NET 8:

```sh
dotnet run --project 11-My-Playlist/MyPlaylist.csproj
```
