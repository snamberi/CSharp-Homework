using Lesson25;
using System.Globalization;
using System.Text;
using System.Text.Json;

Console.OutputEncoding = Encoding.UTF8;

List<User> users;
List<Room> rooms;

try
{
    users = JsonStorage.Load<User>("Users.json");
    rooms = JsonStorage.Load<Room>("Rooms.json");

    User.UserCount = users.Count == 0 ? 0 : users.Max(u => u.Id);

    if (!JsonStorage.Exists("Users.json"))
    {
        users.Add(new User("Demo Guest", "guest@example.com", ""));
        users.Add(new User("Demo Visitor", "visitor@example.com", ""));
        JsonStorage.Save("Users.json", users);
    }

    if (!JsonStorage.Exists("Rooms.json"))
    {
        rooms.Add(new Room { Id = 1, HotelName = "City Hotel", Number = "101", PricePerNight = 80m });
        rooms.Add(new Room { Id = 2, HotelName = "City Hotel", Number = "102", PricePerNight = 120m });
        rooms.Add(new Room { Id = 3, HotelName = "Garden Hotel", Number = "201", PricePerNight = 150m });
        JsonStorage.Save("Rooms.json", rooms);
    }
}
catch (Exception ex) when (ex is IOException || ex is JsonException || ex is UnauthorizedAccessException)
{
    Console.WriteLine("Unable to load JSON data: " + ex.Message);
    return;
}

while (true)
{
    Console.WriteLine("\nHotel Reservation System");
    Console.WriteLine("1. View users");
    Console.WriteLine("2. Add user");
    Console.WriteLine("3. View rooms");
    Console.WriteLine("4. Reserve room");
    Console.WriteLine("5. View user reservations");
    Console.WriteLine("6. Cancel reservation");
    Console.WriteLine("0. Exit");

    try
    {
        switch (ReadInt("Choose: "))
        {
            case 0:
                return;
            case 1:
                foreach (User u in users)
                    Console.WriteLine(u);
                break;
            case 2:
                string name = ReadText("Full name: ");
                string email = ReadText("Email (test data): ");
                if (users.Any(u => u.Email.Equals(email, StringComparison.OrdinalIgnoreCase)))
                    throw new ArgumentException("Email already exists.");
                User newUser = new User(name, email, "");
                users.Add(newUser);
                try
                {
                    JsonStorage.Save("Users.json", users);
                }
                catch
                {
                    users.Remove(newUser);
                    throw;
                }
                Console.WriteLine("User saved.");
                break;
            case 3:
                foreach (Room room in rooms)
                    Console.WriteLine(room);
                break;
            case 4:
                User guest = FindUser(users, ReadInt("User ID: "));
                int roomId = ReadInt("Room ID: ");
                Room selected = rooms.FirstOrDefault(r => r.Id == roomId)
                    ?? throw new ArgumentException("Room not found.");

                DateOnly checkIn = ReadDate("Check-in (yyyy-MM-dd): ");
                DateOnly checkOut = ReadDate("Check-out (yyyy-MM-dd): ");

                Reservation reservation = guest.ReserveRoom(selected, checkIn, checkOut, users);
                try
                {
                    JsonStorage.Save("Users.json", users);
                }
                catch
                {
                    guest.Reservations.Remove(reservation);
                    throw;
                }

                Console.WriteLine("Reservation saved: " + reservation);
                break;
            case 5:
                User owner = FindUser(users, ReadInt("User ID: "));
                if (owner.Reservations.Count == 0)
                    Console.WriteLine("No reservations.");
                foreach (Reservation item in owner.Reservations)
                    Console.WriteLine(item);
                break;
            case 6:
                User cancelUser = FindUser(users, ReadInt("User ID: "));
                foreach (Reservation item in cancelUser.Reservations)
                    Console.WriteLine(item);
                Guid reservationId = Guid.Parse(ReadText("Reservation ID: "));
                Reservation toRemove = cancelUser.Reservations.FirstOrDefault(r => r.Id == reservationId)
                    ?? throw new ArgumentException("Reservation not found.");
                int index = cancelUser.Reservations.IndexOf(toRemove);
                cancelUser.Reservations.RemoveAt(index);
                try
                {
                    JsonStorage.Save("Users.json", users);
                }
                catch
                {
                    cancelUser.Reservations.Insert(index, toRemove);
                    throw;
                }
                Console.WriteLine("Reservation cancelled.");
                break;
            default:
                Console.WriteLine("Invalid choice.");
                break;
        }
    }
    catch (EndOfStreamException) { return; }
    catch (Exception ex) when (ex is ArgumentException || ex is FormatException ||
        ex is OverflowException || ex is InvalidOperationException ||
        ex is IOException || ex is JsonException || ex is UnauthorizedAccessException)
    {
        Console.WriteLine("Error: " + ex.Message);
    }
}

static User FindUser(List<User> users, int id)
{
    return users.FirstOrDefault(u => u.Id == id)
        ?? throw new ArgumentException("User not found.");
}

static string ReadText(string prompt)
{
    Console.Write(prompt);
    string input = Console.ReadLine() ?? throw new EndOfStreamException();
    if (string.IsNullOrWhiteSpace(input))
        throw new ArgumentException("Value cannot be empty.");
    return input.Trim();
}

static int ReadInt(string prompt) => int.Parse(ReadText(prompt));

static DateOnly ReadDate(string prompt)
{
    return DateOnly.ParseExact(ReadText(prompt), "yyyy-MM-dd", CultureInfo.InvariantCulture);
}
