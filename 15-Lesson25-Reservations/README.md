# Lesson25 - Hotel Reservations

Extends the supplied Lesson25 project. The original User model, static ID counter, System.Text.Json and Unicode serializer settings are retained. Room and Reservation models are added because the supplied project only contained User.

User.ReserveRoom creates a dated reservation, checks availability across all users, and calculates the total price. A console menu supports listing rooms and users, booking, listing bookings and cancellation.

Users and their reservations are saved in Users.json; room information is saved in Rooms.json. Both are loaded on startup. JSON files are located in Data inside the application output directory rather than a hardcoded Windows path. Password is excluded from JSON and console output; this is a classroom simulation, not an authentication system.

Requires .NET 10.

```sh
dotnet run --project 15-Lesson25-Reservations/Lesson25.csproj
```

Test with future dates: book a room, restart the application, confirm the reservation persists, and try booking overlapping dates as another user. Non-overlapping dates are allowed.
