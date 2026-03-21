namespace APBD_ZADANIA_Z2.users;

public abstract class User(int id, string name, string surname)
{
    public int Id { get; set; } = id;
    public string Name { get; set; } = name;
    public string Surname { get; set; } = surname;
}