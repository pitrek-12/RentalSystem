using RentalSystem.Enums;
using RentalSystem.Models.Equipment;
using RentalSystem.Models.Rental;
using RentalSystem.Models.Users;

namespace RentalSystem.Services;

public class RentalService
{
    private List<Rental> _rentals = new();

    private const decimal DailyPenalty = 10;

    public bool RentEquipment(Users user,
        Equipment equipment,
        int days)
    {
        if (!equipment.IsAvailable())
            return false;

        int active =
            _rentals.Count(r =>
                r.Users.Id == user.Id &&
                !r.IsReturned());

        if (active >= user.MaxActiveRentals)
            return false;

        var rental = new Rental
        {
            Equipment = equipment,
            Users = user,
            RentDate = DateTime.Now,
            DueDate = DateTime.Now.AddDays(days)
        };

        equipment.Status = EquipmentStatus.Rented;

        _rentals.Add(rental);

        return true;
    }

    public decimal ReturnEquipment(int rentalId)
    {
        var rental = _rentals
            .FirstOrDefault(r => r.Id == rentalId);

        if (rental == null)
            return 0;

        rental.ReturnDate = DateTime.Now;

        rental.Equipment.Status =
            EquipmentStatus.Available;

        if (rental.ReturnDate > rental.DueDate)
        {
            int daysLate =
                (rental.ReturnDate.Value -
                 rental.DueDate).Days;

            rental.Penalty =
                daysLate * DailyPenalty;
        }

        return rental.Penalty;
    }
    public List<Rental> GetActiveRentalsByUser(int userId)
    {
        return _rentals
            .Where(r => r.Users.Id == userId && !r.IsReturned())
            .ToList();
    }
    
    public List<Rental> GetOverdueRentals()
    {
        return _rentals
            .Where(r => !r.IsReturned() && r.DueDate < DateTime.Now)
            .ToList();
    }
    
    public List<Rental> GetAllActiveRentals()
    {
        return _rentals
            .Where(r => !r.IsReturned())
            .ToList();
    }
}