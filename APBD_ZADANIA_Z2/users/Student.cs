namespace APBD_ZADANIA_Z2.users;

public class Student(int id, string name, string surname, string index, int year) : User(id, name, surname)
{
    public string Index { get; set; } = index;
    public int Year { get; set; } = year;
}