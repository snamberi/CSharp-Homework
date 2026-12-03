using Lesson24.Models;
using Lesson24.Extentions;
using Lesson24.Enums;

Hotel hotel = new Hotel("City Hotel");
Room room = new Room("101", 2, 100m, hotel);
hotel.Rooms.Add(room);
User user = new User("Demo Guest", "guest@example.com", "", 500m);

Console.WriteLine(hotel.WriteInConsole());
Console.WriteLine(room.WriteInConsole());
Console.WriteLine(user.WriteInConsole());

try
{
    FileHelper<Hotel>.WriteInFile(FILE_TYPES.Hotels, hotel, false);
    FileHelper<Room>.WriteInFile(FILE_TYPES.Rooms, room, false);
    FileHelper<User>.WriteInFile(FILE_TYPES.Users, user, false);
    Console.WriteLine("Example data written to text files.");
}
catch (IOException ex)
{
    Console.WriteLine(ex.Message);
}
