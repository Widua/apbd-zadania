namespace APBD_ZADANIA_Z2.users;

public class Employee(int id, string name, string surname, int basePay, int experience) : User(id, name, surname)
{
    public int BasePay { get; set; } = basePay;
    public int ExperienceYears { get; set; } = experience;
}