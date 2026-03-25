using APBD_ZADANIA_Z2.Registers;
using APBD_ZADANIA_Z2.users;

namespace APBD_ZADANIA_Z2.Commands;

public class CreateUser : ICommand
{
    private readonly UserRegistry _userReg;

    public CreateUser()
    {
        _userReg = UserRegistry.GetInstance();
    }

    public void Execute()
    {
        Console.WriteLine("Podaj imie: ");
        var name = Console.ReadLine()?.Trim();
        Console.WriteLine("Podaj nazwisko: ");
        var surname = Console.ReadLine()?.Trim();

        if (name == null || surname == null)
        {
            Console.WriteLine("You need to type correct name, and surname to register user!");
            return;
        }


        Console.WriteLine("Jakiego typu jest użytkownik: ");
        Console.WriteLine("[1] Student");
        Console.WriteLine("[2] Pracownik");
        var input = Console.ReadLine();
        User? user = null;
        switch (input)
        {
            case "1":
            {
                user = CreateStudent(name, surname);
                if (user == null) return;
                _userReg.AddUser(user);

                break;
            }
            case "2":
            {
                user = CreateEmployee(name, surname);
                if (user == null) return;
                _userReg.AddUser(user);

                break;
            }
            default:
            {
                Console.WriteLine("Type does not exist!");
                return;
            }
        }

        Console.WriteLine($"Dodano użytkownika: {user}");
    }

    private User? CreateEmployee(string name, string surname)
    {
        Console.WriteLine("Enter years of experience: ");
        var experience = Console.ReadLine();
        if (!int.TryParse(experience, out var expYears))
        {
            Console.WriteLine("Invalid int");
            return null;
        }

        Console.WriteLine("Enter base pay");
        var basePay = Console.ReadLine();
        if (!int.TryParse(experience, out var basePayInt))
        {
            Console.WriteLine("Invalid int");
            return null;
        }

        var id = _userReg.GenerateId();
        var employee = new Employee(id, name, surname, basePayInt, expYears);
        return employee;
    }

    private User? CreateStudent(string name, string surname)
    {
        Console.WriteLine("Enter student index: ");
        var index = Console.ReadLine()?.Trim();
        if (index == null)
        {
            Console.WriteLine("You need to provide index");
            return null;
        }

        Console.WriteLine("Enter year of student");
        var yearStr = Console.ReadLine();
        if (!int.TryParse(yearStr, out var year))
        {
            Console.WriteLine("Invalid int");
            return null;
        }

        var id = _userReg.GenerateId();
        var student = new Student(id, name, surname, index, year);

        return student;
    }
}