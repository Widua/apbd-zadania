namespace APBD_ZADANIA_Z2.users;

public class Student(string name, string surname, string index, int year) : User(name, surname)
{
    public string Index { get; set; } = index;
    public int Year { get; set; } = year;
}