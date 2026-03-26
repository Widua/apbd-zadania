using APBD_ZADANIA_Z2.Registers;

namespace APBD_ZADANIA_Z2.Commands;

public class ShowActiveRentals : ICommand
{
    private readonly RentalRegistry _rentalRegistry;

    public ShowActiveRentals()
    {
        _rentalRegistry = RentalRegistry.GetInstance();
    }

    public void Execute()
    {
        Console.WriteLine(_rentalRegistry.RentalTableHeader);
        _rentalRegistry.GetActiveRentals().ForEach(Console.WriteLine);
    }
}