# Lesson24 - JSON File Storage

Extends the supplied Lesson24 hotel project, preserving its models, FILE_TYPES enum, IGeneralInterface and generic FileHelper<T>.

The original hard-coded .txt paths and StreamWriter output are replaced with System.Text.Json serialization and deserialization. Hotels.json, Rooms.json and Users.json are created in Data under the application output directory. The helper supports appending an entity or list and replacing an entire file.

The console menu loads saved data at startup, saves after changes, and provides explicit save and reload operations. Hotel and room relationships and user bookings are restored by IDs, avoiding circular JSON references. Static ID counters are restored from the largest existing ID.

The demo uses local fictional data and does not implement password authentication; Password is deliberately excluded from JSON and console output. Files are individually replaced, not a transactional database.

Requires .NET 10, matching the supplied project.

```sh
dotnet run --project 14-Lesson24-Json/Lesson24.csproj
```

Test: create a hotel, room and demo user; book the room; exit and restart. Verify all data, booking and balance remain.
