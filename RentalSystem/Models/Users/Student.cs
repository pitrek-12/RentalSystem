namespace RentalSystem.Models.Users;

public class Student : Users
{
    public override int MaxActiveRentals => 2;

    public Student(string firstName, string lastName)
        : base(firstName, lastName)
    {
    }
}