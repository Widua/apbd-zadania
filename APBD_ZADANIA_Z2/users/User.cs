namespace APBD_ZADANIA_Z2.users;

public abstract class User(string name, string surname)
{
    public string Name { get; set; } = name;
    public string Surname { get; set; } = surname;
}