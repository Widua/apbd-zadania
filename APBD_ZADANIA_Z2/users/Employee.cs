namespace APBD_ZADANIA_Z2.users;

public class Employee(string name, string surname, int basePay) : User(name, surname)
{
    public int BasePay { get; set; } = basePay;
}