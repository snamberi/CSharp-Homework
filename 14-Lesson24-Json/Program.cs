using Lesson24.Enums;
using Lesson24.Extentions;
using Lesson24.Interfaces;
using Lesson24.Models;
using System.Text.Json;

class Program
{
    static List<Hotel> hotels = new();
    static List<Room> rooms = new();
    static List<User> users = new();

    static void Main()
    {
        try
        {
            Load();
        }
        catch (Exception ex) when (ex is IOException || ex is JsonException || ex is UnauthorizedAccessException)
        {
            Console.WriteLine("Unable to load saved data: " + ex.Message);
            Console.WriteLine("Existing files have not been overwritten.");
            return;
        }

        while (true)
        {
            Console.WriteLine("\nHotel Management");
            Console.WriteLine("1. Show hotels and rooms");
            Console.WriteLine("2. Add hotel");
            Console.WriteLine("3. Add room");
            Console.WriteLine("4. Add user");
            Console.WriteLine("5. Show users");
            Console.WriteLine("6. Book room");
            Console.WriteLine("7. Show user bookings");
            Console.WriteLine("8. Save JSON files");
            Console.WriteLine("9. Reload JSON files");
            Console.WriteLine("0. Save and exit");

            try
            {
                switch (ReadInt("Choose: "))
                {
                    case 0:
                        Save();
                        return;
                    case 1:
                        foreach (Hotel h in hotels)
                        {
                            Console.WriteLine(h.WriteInConsole());
                            foreach (Room room in h.Rooms)
                                Console.WriteLine("  " + room.WriteInConsole());
                        }
                        break;
                    case 2:
                        hotels.Add(new Hotel(ReadText("Hotel name: ")));
                        Save();
                        break;
                    case 3:
                        int hotelId = ReadInt("Hotel ID: ");
                        Hotel hotel = hotels.FirstOrDefault(h => h.Id == hotelId)
                            ?? throw new ArgumentException("Hotel not found.");
                        string number = ReadText("Room number: ");
                        int guests = ReadInt("Guest capacity: ");
                        decimal price = ReadDecimal("Price: ");
                        if (guests <= 0 || price <= 0)
                            throw new ArgumentException("Capacity and price must be positive.");
                        if (hotel.Rooms.Any(r => r.RoomNumber == number))
                            throw new ArgumentException("Room number already exists in this hotel.");
                        Room newRoom = new Room(number, guests, price, hotel);
                        rooms.Add(newRoom);
                        hotel.Rooms.Add(newRoom);
                        Save();
                        break;
                    case 4:
                        string name = ReadText("Full name: ");
                        string email = ReadText("Email (use test data): ");
                        decimal balance = ReadDecimal("Demo balance: ");
                        if (balance < 0)
                            throw new ArgumentException("Balance cannot be negative.");
                        if (users.Any(u => u.Email.Equals(email, StringComparison.OrdinalIgnoreCase)))
                            throw new ArgumentException("Email already exists.");
                        users.Add(new User(name, email, string.Empty, balance));
                        Save();
                        break;
                    case 5:
                        PrintAll(users);
                        break;
                    case 6:
                        int userId = ReadInt("User ID: ");
                        int roomId = ReadInt("Room ID: ");
                        User user = users.FirstOrDefault(u => u.Id == userId)
                            ?? throw new ArgumentException("User not found.");
                        Room selected = rooms.FirstOrDefault(r => r.Id == roomId)
                            ?? throw new ArgumentException("Room not found.");
                        if (users.Any(u => u.BookedRoomIds.Contains(roomId)))
                            throw new InvalidOperationException("Room is already booked.");
                        if (user.Balance < selected.Price)
                            throw new InvalidOperationException("Insufficient balance.");
                        user.Balance -= selected.Price;
                        user.BookedRooms.Add(selected);
                        user.BookedRoomIds.Add(selected.Id);
                        Save();
                        Console.WriteLine("Room booked.");
                        break;
                    case 7:
                        int bookingUserId = ReadInt("User ID: ");
                        User bookingUser = users.FirstOrDefault(u => u.Id == bookingUserId)
                            ?? throw new ArgumentException("User not found.");
                        PrintAll(bookingUser.BookedRooms);
                        break;
                    case 8:
                        Save();
                        break;
                    case 9:
                        Load();
                        break;
                    default:
                        Console.WriteLine("Invalid option.");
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
    }

    static void Save()
    {
        FileHelper<Hotel>.WriteInFile(FILE_TYPES.Hotels, hotels, false);
        FileHelper<Room>.WriteInFile(FILE_TYPES.Rooms, rooms, false);
        FileHelper<User>.WriteInFile(FILE_TYPES.Users, users, false);
        Console.WriteLine("JSON data saved.");
    }

    static void Load()
    {
        // Read into temporary lists before replacing the active data.
        List<Hotel> loadedHotels = FileHelper<Hotel>.ReadFromFile(FILE_TYPES.Hotels);
        List<Room> loadedRooms = FileHelper<Room>.ReadFromFile(FILE_TYPES.Rooms);
        List<User> loadedUsers = FileHelper<User>.ReadFromFile(FILE_TYPES.Users);

        foreach (Room room in loadedRooms)
        {
            room.Hotel = loadedHotels.FirstOrDefault(h => h.Id == room.HotelId);
            room.Hotel?.Rooms.Add(room);
        }

        foreach (User user in loadedUsers)
        {
            user.Rooms = loadedRooms.Where(r => user.RoomIds.Contains(r.Id)).ToList();
            user.BookedRooms = loadedRooms.Where(r => user.BookedRoomIds.Contains(r.Id)).ToList();
        }

        hotels = loadedHotels;
        rooms = loadedRooms;
        users = loadedUsers;

        Hotel.HotelCount = hotels.Count == 0 ? 0 : hotels.Max(h => h.Id);
        Room.RoomCount = rooms.Count == 0 ? 0 : rooms.Max(r => r.Id);
        User.UserCount = users.Count == 0 ? 0 : users.Max(u => u.Id);
        Console.WriteLine($"Loaded {hotels.Count} hotels, {rooms.Count} rooms, {users.Count} users.");
    }

    static void PrintAll<T>(List<T> items) where T : IGeneralInterface
    {
        if (items.Count == 0) Console.WriteLine("No items found.");
        foreach (T item in items) Console.WriteLine(item.WriteInConsole());
    }

    static string ReadText(string prompt)
    {
        Console.Write(prompt);
        string text = Console.ReadLine() ?? throw new EndOfStreamException();
        if (string.IsNullOrWhiteSpace(text))
            throw new ArgumentException("Value cannot be empty.");
        return text.Trim();
    }

    static int ReadInt(string prompt) => int.Parse(ReadText(prompt));
    static decimal ReadDecimal(string prompt) => decimal.Parse(ReadText(prompt));
}
