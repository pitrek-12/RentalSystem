using RentalSystem.Models.Users;

namespace RentalSystem.Services;

public class UserService
{
    private List<Users> _users = new();

    public void AddUser(Users user)
    {
        _users.Add(user);
    }

    public Users GetUserById(int id)
    {
        return _users
            .FirstOrDefault(u => u.Id == id);
    }

    public List<Users> GetAllUsers()
    {
        return _users;
    }
}