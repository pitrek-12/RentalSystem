namespace RentalSystem.Models.Users
{
public class Employee : Users
{
    public override int MaxActiveRentals => 5;

    public Employee(string firstName, string lastName)
        : base(firstName, lastName)
      {
      }
    
    }
}