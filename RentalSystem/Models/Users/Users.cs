namespace RentalSystem.Models.Users;

public abstract class Users
{
    private static int _idCounter = 1;

    public int Id { get; private set; }
    public string FirstName { get; set; }
    public string LastName { get; set; }

    public abstract int MaxActiveRentals { get; }

    protected Users(string firstName, string lastName)
    {
        Id = _idCounter++;
        FirstName = firstName;
        LastName = lastName;
    }
}