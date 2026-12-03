namespace Lesson25;

internal class Room
{
    public int Id { get; set; }
    public string HotelName { get; set; } = string.Empty;
    public string Number { get; set; } = string.Empty;
    public decimal PricePerNight { get; set; }

    public override string ToString()
    {
        return $"{Id}. {HotelName} - Room {Number} | {PricePerNight:F2} GEL/night";
    }
}
