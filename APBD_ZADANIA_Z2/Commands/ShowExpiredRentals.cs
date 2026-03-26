using APBD_ZADANIA_Z2.Registers;

namespace APBD_ZADANIA_Z2.Commands;

public class ShowExpiredRentals : ICommand
{
    private readonly RentalRegistry _rentalRegistry;

    public ShowExpiredRentals()
    {
        _rentalRegistry = RentalRegistry.GetInstance();
    }

    public void Execute()
    {
        Console.WriteLine("ID | UserID | DeviceId | StartDate | EndDate | ReturnDate | Cost");
        _rentalRegistry.GetExpiredRentals().ForEach(Console.WriteLine);
    }
}