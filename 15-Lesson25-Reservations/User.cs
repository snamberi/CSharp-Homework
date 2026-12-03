using System.Text.Json.Serialization;

namespace Lesson25;

internal class User
{
    public int Id { get; set; }
    public string Fullname { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    [JsonIgnore]
    public string Password { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public static int UserCount { get; set; }
    public List<Reservation> Reservations { get; set; } = new();

    public User() { }

    public User(string fullname, string email, string password)
    {
        Id = ++UserCount;
        Fullname = fullname;
        Email = email;
        Password = password;
    }

    public Reservation ReserveRoom(Room room, DateOnly checkIn, DateOnly checkOut,
        List<User> users)
    {
        if (checkIn < DateOnly.FromDateTime(DateTime.Today) || checkOut <= checkIn)
            throw new ArgumentException("Choose valid future reservation dates.");

        bool occupied = users.SelectMany(u => u.Reservations).Any(r =>
            r.RoomId == room.Id && checkIn < r.CheckOut && checkOut > r.CheckIn);

        if (occupied)
            throw new InvalidOperationException("Room is unavailable for these dates.");

        Reservation reservation = new Reservation
        {
            Id = Guid.NewGuid(),
            UserId = Id,
            RoomId = room.Id,
            CheckIn = checkIn,
            CheckOut = checkOut,
            TotalPrice = room.PricePerNight * (checkOut.DayNumber - checkIn.DayNumber)
        };

        Reservations.Add(reservation);
        return reservation;
    }

    public override string ToString()
    {
        return $"[{Id}]: {Fullname}, {Email}, {CreatedAt:g}";
    }
}
