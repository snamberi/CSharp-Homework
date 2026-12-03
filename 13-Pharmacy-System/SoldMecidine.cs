// Class name follows the spelling in the assignment.
public class SoldMecidine
{
    public int MedicineId { get; }
    public string MedicineName { get; }
    public int UserId { get; }
    public string Username { get; }
    public int Quantity { get; }
    public decimal UnitPrice { get; }
    public decimal Total => UnitPrice * Quantity;
    public DateTime SoldAt { get; }

    public SoldMecidine(Medicine medicine, User user, int quantity)
    {
        MedicineId = medicine.Id;
        MedicineName = medicine.Name;
        UserId = user.Id;
        Username = user.Username;
        Quantity = quantity;
        UnitPrice = medicine.Price;
        SoldAt = DateTime.Now;
    }

    public override string ToString()
    {
        return $"{SoldAt:g} | {Username} | {MedicineName} x{Quantity} | {Total:F2} GEL";
    }
}
