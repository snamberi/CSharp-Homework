using Lesson24.Interfaces;
using System.Text.Json.Serialization;

namespace Lesson24.Models
{
    internal class Room : IGeneralInterface
    {
        public int Id { get; set; }
        public string RoomNumber { get; set; } = string.Empty;
        public int GuestCount { get; set; }
        public decimal Price { get; set; }
        public int HotelId { get; set; }

        [JsonIgnore]
        public Hotel? Hotel { get; set; }

        public static int RoomCount { get; set; }

        public Room() { }

        public Room(string roomNumber, int guestCount, decimal price, Hotel hotel)
        {
            Id = ++RoomCount;
            RoomNumber = roomNumber;
            GuestCount = guestCount;
            Price = price;
            Hotel = hotel;
            HotelId = hotel.Id;
        }

        public string WriteInConsole() => $"[{Id}]: {RoomNumber}, {GuestCount} guests, {Price:F2} GEL, {Hotel?.HotelName}";
        public override string ToString() => $"{Id}|{RoomNumber}|{GuestCount}|{Price}|{HotelId}";
    }
}
