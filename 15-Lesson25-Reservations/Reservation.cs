namespace Lesson25;

internal class Reservation
{
    public Guid Id { get; set; }
    public int UserId { get; set; }
    public int RoomId { get; set; }
    public DateOnly CheckIn { get; set; }
    public DateOnly CheckOut { get; set; }
    public decimal TotalPrice { get; set; }

    public override string ToString()
    {
        return $"{Id} | Room ID: {RoomId} | {CheckIn:yyyy-MM-dd} to {CheckOut:yyyy-MM-dd} | {TotalPrice:F2} GEL";
    }
}
