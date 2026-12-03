using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        Pharmacy pharmacy = new Pharmacy();
        User admin = new User(1, "Admin", USER_TYPE.ADMIN);
        User customer = new User(2, "Customer", USER_TYPE.REGULAR);
        pharmacy.AddUser(admin);
        pharmacy.AddUser(customer);

        pharmacy.AddMedicine(admin, new Medicine(1, "Relief Tablets", MEDICINE_PURPOSE.PAIN_RELIEF, 8.50m, 20));
        pharmacy.AddMedicine(admin, new Medicine(2, "Allergy Tablets", MEDICINE_PURPOSE.ALLERGY, 12m, 15));
        pharmacy.AddMedicine(admin, new Medicine(3, "Cold Syrup", MEDICINE_PURPOSE.COLD, 10.50m, 8));
        pharmacy.AddMedicine(admin, new Medicine(4, "Vitamin Mix", MEDICINE_PURPOSE.VITAMINS, 16m, 4));
        pharmacy.AddMedicine(admin, new Medicine(5, "Care Cream", MEDICINE_PURPOSE.OTHER, 9m, 3));

        Console.WriteLine("Pharmacy simulation - demonstration products only.");

        while (true)
        {
            try
            {
                Console.WriteLine("\nSelect demo user: 1. Admin  2. Regular  0. Exit");
                int id = ReadInt("Choose: ");
                if (id == 0) return;

                User user = pharmacy.GetUser(id);
                RunMenu(pharmacy, user);
            }
            catch (System.IO.EndOfStreamException) { return; }
            catch (Exception ex) { Console.WriteLine("Error: " + ex.Message); }
        }
    }

    static void RunMenu(Pharmacy pharmacy, User user)
    {
        while (true)
        {
            Console.WriteLine($"\nPharmacy | {user.Username} ({user.Type})");
            Console.WriteLine("1. List medicines");
            Console.WriteLine("2. Search by name");
            Console.WriteLine("3. Filter by purpose");
            Console.WriteLine("4. Purchase medicine");
            Console.WriteLine("5. Sales history");

            if (user.Type == USER_TYPE.ADMIN)
            {
                Console.WriteLine("6. Add medicine");
                Console.WriteLine("7. Restock");
                Console.WriteLine("8. Change price");
                Console.WriteLine("9. Remove medicine");
                Console.WriteLine("10. Low stock");
                Console.WriteLine("11. Sales report");
            }

            Console.WriteLine("0. Switch user");

            try
            {
                int choice = ReadInt("Choose: ");

                switch (choice)
                {
                    case 0:
                        return;
                    case 1:
                        PrintMedicines(pharmacy.GetAllMedicines());
                        break;
                    case 2:
                        PrintMedicines(pharmacy.Search(ReadText("Name: ")));
                        break;
                    case 3:
                        PrintMedicines(pharmacy.FilterByPurpose(ReadPurpose()));
                        break;
                    case 4:
                        int id = ReadInt("Medicine ID: ");
                        int quantity = ReadInt("Quantity: ");
                        SoldMecidine sale = pharmacy.Purchase(user, id, quantity);
                        Console.WriteLine("Purchase successful: " + sale);
                        break;
                    case 5:
                        List<SoldMecidine> sales = pharmacy.GetSales(user);
                        if (sales.Count == 0) Console.WriteLine("No sales found.");
                        foreach (SoldMecidine item in sales) Console.WriteLine(item);
                        break;
                    case 6:
                        if (user.Type != USER_TYPE.ADMIN)
                            throw new AccessDeniedException("Admin access required.");
                        int newId = ReadInt("New ID: ");
                        string name = ReadText("Name: ");
                        MEDICINE_PURPOSE purpose = ReadPurpose();
                        decimal price = ReadDecimal("Price: ");
                        int stock = ReadInt("Stock: ");
                        pharmacy.AddMedicine(user, new Medicine(newId, name, purpose, price, stock));
                        Console.WriteLine("Medicine added.");
                        break;
                    case 7:
                        pharmacy.Restock(user, ReadInt("Medicine ID: "), ReadInt("Quantity: "));
                        Console.WriteLine("Stock updated.");
                        break;
                    case 8:
                        pharmacy.ChangePrice(user, ReadInt("Medicine ID: "), ReadDecimal("New price: "));
                        Console.WriteLine("Price updated.");
                        break;
                    case 9:
                        pharmacy.RemoveMedicine(user, ReadInt("Medicine ID: "));
                        Console.WriteLine("Medicine removed.");
                        break;
                    case 10:
                        PrintMedicines(pharmacy.LowStock(user));
                        break;
                    case 11:
                        pharmacy.PrintSalesReport(user);
                        break;
                    default:
                        Console.WriteLine("Invalid option.");
                        break;
                }
            }
            catch (System.IO.EndOfStreamException) { throw; }
            catch (MedicineNotFoundException ex) { Console.WriteLine(ex.Message); }
            catch (InsufficientStockException ex) { Console.WriteLine(ex.Message); }
            catch (InvalidQuantityException ex) { Console.WriteLine(ex.Message); }
            catch (AccessDeniedException ex) { Console.WriteLine(ex.Message); }
            catch (FormatException) { Console.WriteLine("Invalid number."); }
            catch (OverflowException) { Console.WriteLine("Number is outside the allowed range."); }
            catch (ArgumentException ex) { Console.WriteLine(ex.Message); }
        }
    }

    static void PrintMedicines(List<Medicine> medicines)
    {
        if (medicines.Count == 0) Console.WriteLine("No medicines found.");
        foreach (Medicine medicine in medicines) Console.WriteLine(medicine);
    }

    static MEDICINE_PURPOSE ReadPurpose()
    {
        foreach (MEDICINE_PURPOSE purpose in Enum.GetValues<MEDICINE_PURPOSE>())
            Console.WriteLine($"{(int)purpose}. {purpose}");

        int value = ReadInt("Purpose: ");
        if (!Enum.IsDefined(typeof(MEDICINE_PURPOSE), value))
            throw new ArgumentException("Invalid purpose.");
        return (MEDICINE_PURPOSE)value;
    }

    static string ReadText(string prompt)
    {
        Console.Write(prompt);
        return Console.ReadLine() ?? throw new System.IO.EndOfStreamException();
    }

    static int ReadInt(string prompt) => int.Parse(ReadText(prompt));
    static decimal ReadDecimal(string prompt) => decimal.Parse(ReadText(prompt));
}
