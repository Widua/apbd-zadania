using APBD_ZADANIA_Z2.devices;
using APBD_ZADANIA_Z2.Registers;
using APBD_ZADANIA_Z2.rental;
using APBD_ZADANIA_Z2.users;

namespace APBD_ZADANIA_Z2.Commands;

public class RentDevice : ICommand
{
    private readonly int _defaultRentingCost = 20;
    private readonly DeviceRegistry _deviceRegistry;
    private readonly RentalRegistry _rentalRegistry;
    private readonly UserRegistry _userRegistry;

    public RentDevice()
    {
        _userRegistry = UserRegistry.GetInstance();
        _deviceRegistry = DeviceRegistry.GetInstance();
        _rentalRegistry = RentalRegistry.GetInstance();
    }

    public void Execute()
    {
        Console.WriteLine("Wybierz użytkownika: ");
        Console.WriteLine(_userRegistry.UserTableHeader);
        _userRegistry.GetUsers().ForEach(Console.WriteLine);
        var UserIdInput = Console.ReadLine();
        if (!int.TryParse(UserIdInput, out var userId))
        {
            Console.WriteLine("Złe Id");
            return;
        }

        var user = _userRegistry.GetUserById(userId);
        if (user == null)
        {
            Console.WriteLine("Id ktore podałeś nie istnieje!");
            return;
        }

        Console.WriteLine("Wybierz urządzenie: ");
        Console.WriteLine(_deviceRegistry.DevicesTableHeader);
        _deviceRegistry.GetDevicesByStatus(DeviceStatus.InStorage).ForEach(Console.WriteLine);
        var DeviceIdInput = Console.ReadLine();
        if (!int.TryParse(DeviceIdInput, out var deviceId))
        {
            Console.WriteLine("Złe ID");
            return;
        }

        var device = _deviceRegistry.GetDeviceById(deviceId);
        if (device == null || device.Status != DeviceStatus.InStorage)
        {
            Console.WriteLine("Podane urządzenie nie istnieje, lub jest niedostępne");
            return;
        }

        var currentRentals = _rentalRegistry.GetRentalByUserId(user.Id)
            .Where(rental => rental.ReturnDate == null)
            .ToList();

        if (user.GetType() == typeof(Student) && currentRentals.Count >= 2)
        {
            Console.WriteLine("Student może mieć maksymalnie dwa aktywne wyporzyczenia!");
            return;
        }

        if (user.GetType() == typeof(Employee) && currentRentals.Count >= 5)
        {
            Console.WriteLine("Pracownik może mieć maksymalnie pięć aktywnych wypozyczeń!");
            return;
        }

        var currentDate = DateTime.Now;
        var endDate = DateTime.Now.AddDays(60);

        var rentalId = _rentalRegistry.GenerateId();

        device.Status = DeviceStatus.Rented;
        _deviceRegistry.AddDevice(device);

        var rental = new Rental(user.Id, device.Id, rentalId, currentDate, endDate, _defaultRentingCost);
        _rentalRegistry.AddRental(rental);
    }
}