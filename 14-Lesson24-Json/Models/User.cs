using Lesson24.Interfaces;
using System.Text.Json.Serialization;

namespace Lesson24.Models
{
    internal class User : IGeneralInterface
    {
        public int Id { get; set; }
        public string Fullname { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        [JsonIgnore]
        public string Password { get; set; } = string.Empty;
        public decimal Balance { get; set; }

        public List<int> RoomIds { get; set; } = new();
        public List<int> BookedRoomIds { get; set; } = new();
        [JsonIgnore]
        public List<Room> Rooms { get; set; } = new();
        [JsonIgnore]
        public List<Room> BookedRooms { get; set; } = new();

        public static int UserCount { get; set; }

        public User() { }

        public User(string fullname, string email, string password, decimal balance)
        {
            Id = ++UserCount;
            Fullname = fullname;
            Email = email;
            Password = password;
            Balance = balance;
        }

        public string WriteInConsole() => $"[{Id}]: {Fullname}, {Email}, {Balance:F2} GEL";
        public override string ToString() => $"{Id}|{Fullname}|{Email}|{Balance}";
    }
}
