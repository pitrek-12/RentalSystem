namespace RentalSystem.Models.Rental;
using RentalSystem.Models.Equipment;
using RentalSystem.Models.Users;

    public class Rental
    {
        public int Id { get;}

        public Equipment Equipment { get; set; }
        public Users Users { get; set; }

        public DateTime RentDate { get; set; }
        public DateTime DueDate { get; set; }

        public DateTime? ReturnDate { get; set; }

        public decimal Penalty { get; set; }

        public bool IsReturned()
        {
            return ReturnDate != null;
        }

        public bool IsOverdue()
        {
            return !IsReturned() && DateTime.Now > DueDate;
        }
    }
