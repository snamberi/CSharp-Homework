using Lesson24.Interfaces;
using System.Text.Json.Serialization;

namespace Lesson24.Models
{
    internal class Hotel : IGeneralInterface
    {
        public int Id { get; set; }
        public string HotelName { get; set; } = string.Empty;
        [JsonIgnore]
        public List<Room> Rooms { get; set; } = new();
        public static int HotelCount { get; set; }

        public Hotel() { }

        public Hotel(string hotelName)
        {
            Id = ++HotelCount;
            HotelName = hotelName;
        }

        public string WriteInConsole() => $"[{Id}]: {HotelName}";
        public override string ToString() => $"{Id}|{HotelName}";
    }
}
