using APBD_ZADANIA_Z2.users;

namespace APBD_ZADANIA_Z2.Registers;

public class UserRegistry
{
    private static UserRegistry? _instance;
    private readonly List<User> _users;

    private UserRegistry()
    {
        _users = new List<User>();
    }

    public static UserRegistry GetInstance()
    {
        if (_instance == null) _instance = new UserRegistry();
        return _instance;
    }

    public void AddUser(User user)
    {
        _users.Add(user);
    }

    public User GetUserById(int id)
    {
        foreach (var user in _users)
            if (user.Id == id)
                return user;

        throw new UserDoesNotExistException();
    }

    public List<Student> GetStudents()
    {
        var result = new List<Student>();

        foreach (var user in _users)
            if (user.GetType() == typeof(Student))
                result.Add((Student)user);

        return result;
    }

    public List<Employee> GetEmployees()
    {
        var result = new List<Employee>();
        foreach (var user in _users)
            if (user.GetType() == typeof(Employee))
                result.Add((Employee)user);

        return result;
    }

    public int GenerateId()
    {
        return !_users.Any() ? 1 : _users.Select(x => x.Id).Max() + 1;
    }
}

public class UserDoesNotExistException : Exception
{
}