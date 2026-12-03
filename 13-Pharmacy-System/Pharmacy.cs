using System;
using System.Collections.Generic;
using System.Linq;

public class Pharmacy
{
    private readonly List<Medicine> medicines = new();
    private readonly List<SoldMecidine> sales = new();
    private readonly Dictionary<int, User> users = new();

    public void AddUser(User user)
    {
        users.Add(user.Id, user);
    }

    public User GetUser(int id)
    {
        if (!users.TryGetValue(id, out User? user))
            throw new ArgumentException("User not found.");
        return user;
    }

    private void RequireAdmin(User user)
    {
        if (user.Type != USER_TYPE.ADMIN)
            throw new AccessDeniedException("Only administrators can perform this action.");
    }

    public void AddMedicine(User user, Medicine medicine)
    {
        RequireAdmin(user);

        if (medicines.Any(m => m.Id == medicine.Id))
            throw new ArgumentException("Medicine ID already exists.");

        medicines.Add(medicine);
    }

    private Medicine GetMedicine(int id)
    {
        return medicines.FirstOrDefault(m => m.Id == id)
            ?? throw new MedicineNotFoundException("Medicine not found.");
    }

    public void Restock(User user, int id, int quantity)
    {
        RequireAdmin(user);
        GetMedicine(id).Restock(quantity);
    }

    public void ChangePrice(User user, int id, decimal price)
    {
        RequireAdmin(user);
        GetMedicine(id).SetPrice(price);
    }

    public void RemoveMedicine(User user, int id)
    {
        RequireAdmin(user);
        medicines.Remove(GetMedicine(id));
    }

    public List<Medicine> GetAllMedicines()
    {
        return medicines.OrderBy(m => m.Name).ToList();
    }

    public List<Medicine> Search(string text)
    {
        return medicines.Where(m => m.Name.Contains(text, StringComparison.OrdinalIgnoreCase))
            .OrderBy(m => m.Name).ToList();
    }

    public List<Medicine> FilterByPurpose(MEDICINE_PURPOSE purpose)
    {
        return medicines.Where(m => m.Purpose == purpose)
            .OrderBy(m => m.Price).ToList();
    }

    public List<Medicine> LowStock(User user)
    {
        RequireAdmin(user);
        return medicines.Where(m => m.Stock <= 5).OrderBy(m => m.Stock).ToList();
    }

    public SoldMecidine Purchase(User user, int id, int quantity)
    {
        Medicine medicine = GetMedicine(id);
        medicine.Sell(quantity);

        SoldMecidine sale = new SoldMecidine(medicine, user, quantity);
        sales.Add(sale);
        return sale;
    }

    public List<SoldMecidine> GetSales(User user)
    {
        return sales.Where(s => user.Type == USER_TYPE.ADMIN || s.UserId == user.Id)
            .OrderByDescending(s => s.SoldAt).ToList();
    }

    public void PrintSalesReport(User user)
    {
        RequireAdmin(user);

        Console.WriteLine($"Transactions: {sales.Count}");
        Console.WriteLine($"Units sold: {sales.Sum(s => s.Quantity)}");
        Console.WriteLine($"Total revenue: {sales.Sum(s => s.Total):F2} GEL");

        var groups = sales.GroupBy(s => s.MedicineId)
            .Select(g => new
            {
                Name = g.First().MedicineName,
                Quantity = g.Sum(s => s.Quantity),
                Revenue = g.Sum(s => s.Total)
            })
            .OrderByDescending(g => g.Revenue);

        foreach (var group in groups)
            Console.WriteLine($"{group.Name}: {group.Quantity} units, {group.Revenue:F2} GEL");
    }
}
