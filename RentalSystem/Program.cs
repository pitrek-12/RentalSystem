using System;
using System.Linq;
using RentalSystem.Models.Equipment;
using RentalSystem.Models.Users;
using RentalSystem.Services;
using RentalSystem.Enums;

class Program
{
    static EquipmentService equipmentService = new EquipmentService();
    static UserService userService = new UserService();
    static RentalService rentalService = new RentalService();

    static void Main()
    {
        while (true)
        {
            ShowMenu();
            string option = Console.ReadLine();

            switch (option)
            {
                case "1": AddUser(); break;
                case "2": AddEquipment(); break;
                case "3": ShowAllEquipment(); break;
                case "4": ShowAvailableEquipment(); break;
                case "5": RentEquipment(); break;
                case "6": ReturnEquipment(); break;
                case "7": MarkEquipmentUnavailable(); break;
                case "8": ShowUserRentals(); break;
                case "9": ShowOverdueRentals(); break;
                case "10": GenerateReport(); break;
                case "11": ShowAllUsers(); break;
                case "0": return;
                default: Console.WriteLine("Wrong option"); break;
            }
        }
    }

    static void ShowMenu()
    {
        Console.WriteLine("\n=== MENU ===");
        Console.WriteLine("1. Add user");
        Console.WriteLine("2. Add equipment");
        Console.WriteLine("3. Show all equipment");
        Console.WriteLine("4. Show available equipment");
        Console.WriteLine("5. Rent equipment");
        Console.WriteLine("6. Return equipment");
        Console.WriteLine("7. Mark equipment unavailable");
        Console.WriteLine("8. Show user rentals");
        Console.WriteLine("9. Show overdue rentals");
        Console.WriteLine("10. Generate report");
        Console.WriteLine("11. Show all users");
        Console.WriteLine("0. Exit");
    }

    static void AddUser()
    {
        Console.Write("First name: ");
        string firstName = Console.ReadLine();
        Console.Write("Last name: ");
        string lastName = Console.ReadLine();

        Console.WriteLine("1 - Student");
        Console.WriteLine("2 - Employee");
        string type = Console.ReadLine();

        Users user = (type == "1")
            ? new Student(firstName, lastName)
            : new Employee(firstName, lastName);

        userService.AddUser(user);
        Console.WriteLine("User added!");
    }

    static void AddEquipment()
    {
        Console.WriteLine("Choose equipment type:");
        Console.WriteLine("1 - Laptop");
        Console.WriteLine("2 - Projector");
        Console.WriteLine("3 - Camera");
        string type = Console.ReadLine();

        Console.Write("Name: ");
        string name = Console.ReadLine();

        Equipment equipment = null;

        switch (type)
        {
            case "1":
                Console.Write("RAM (GB): ");
                int ram = int.Parse(Console.ReadLine());
                Console.Write("Processor: ");
                string processor = Console.ReadLine();
                equipment = new Laptop(name, ram, processor);
                break;
            case "2":
                Console.Write("Resolution: ");
                string res = Console.ReadLine();
                Console.Write("Lumens: ");
                int lumens = int.Parse(Console.ReadLine());
                equipment = new Projector(name, lumens, res);
                break;
            case "3":
                Console.Write("Megapixels: ");
                int mp = int.Parse(Console.ReadLine());

                bool hasVideo = false;
                while (true)
                {
                    Console.Write("Video Record (yes/no): ");
                    string input = Console.ReadLine()?.Trim().ToLower();

                    if (input == "yes")
                    {
                        hasVideo = true;
                        break;
                    }
                    else if (input == "no")
                    {
                        hasVideo = false;
                        break;
                    }
                    else
                    {
                        Console.WriteLine("Wrong value. Enter 'yes' or 'no'.");
                    }
                }

                equipment = new Camera(name, mp, hasVideo);
                break;
        }

        if (equipment != null)
        {
            equipmentService.AddEquipment(equipment);
            Console.WriteLine($"{equipment.GetType().Name} added!");
        }
    }

    static void ShowAllEquipment()
    {
        foreach (var e in equipmentService.GetAllEquipment())
        {
            Console.WriteLine($"{e.Id}. {e.Name} - {e.Status}");
        }
    }

    static void ShowAvailableEquipment()
    {
        foreach (var e in equipmentService.GetAvailableEquipment())
        {
            Console.WriteLine($"{e.Id}. {e.Name} - {e.Status}");
        }
    }

    static void RentEquipment()
    {
        Console.Write("User ID: ");
        int userId = int.Parse(Console.ReadLine());
        Console.Write("Equipment ID: ");
        int equipmentId = int.Parse(Console.ReadLine());
        Console.Write("Days to rent: ");
        int days = int.Parse(Console.ReadLine());

        var user = userService.GetUserById(userId);
        var equipment = equipmentService.GetEquipmentById(equipmentId);

        if (user == null || equipment == null)
        {
            Console.WriteLine("Invalid user or equipment ID.");
            return;
        }

        if (rentalService.RentEquipment(user, equipment, days))
            Console.WriteLine("Equipment rented successfully!");
        else
            Console.WriteLine("Cannot rent equipment (unavailable or user limit reached).");
    }

    static void ReturnEquipment()
    {
        Console.Write("Rental ID: ");
        int rentalId = int.Parse(Console.ReadLine());
        decimal penalty = rentalService.ReturnEquipment(rentalId);
        Console.WriteLine($"Equipment returned. Penalty: {penalty} PLN");
    }

    static void MarkEquipmentUnavailable()
    {
        Console.Write("Equipment ID to mark as unavailable: ");
        int id = int.Parse(Console.ReadLine());
        var equipment = equipmentService.GetEquipmentById(id);
        if (equipment != null)
        {
            equipment.Status = EquipmentStatus.Unavailable;
            Console.WriteLine($"{equipment.Name} marked as unavailable.");
        }
    }

    static void ShowUserRentals()
    {
        Console.Write("User ID: ");
        int userId = int.Parse(Console.ReadLine());
        var rentals = rentalService.GetActiveRentalsByUser(userId);
        foreach (var r in rentals)
        {
            Console.WriteLine($"{r.Id}. {r.Equipment.Name} - Due: {r.DueDate}");
        }
    }

    
    static void ShowOverdueRentals()
    {
        var overdue = rentalService.GetOverdueRentals();
        foreach (var r in overdue)
        {
            Console.WriteLine($"{r.Id}. {r.Equipment.Name} - User: {r.Users.FirstName} {r.Users.LastName} - Due: {r.DueDate}");
        }
    }
    static void ShowAllUsers()
    {
        var users = userService.GetAllUsers();

        if (users.Count == 0)
        {
            Console.WriteLine("No registered users.");
            return;
        }

        Console.WriteLine("=== Users list ===");
        foreach (var u in users)
        {
            Console.WriteLine($"{u.Id}. {u.FirstName} {u.LastName} - Typ: {u.GetType().Name}");
        }
    }
    static void GenerateReport()
    {
        Console.WriteLine("=== Equipment Report ===");
        Console.WriteLine("All equipment:");
        ShowAllEquipment();

        Console.WriteLine("\nAvailable equipment:");
        ShowAvailableEquipment();

        Console.WriteLine($"\nTotal active rentals: {rentalService.GetAllActiveRentals().Count()}");
    }
}