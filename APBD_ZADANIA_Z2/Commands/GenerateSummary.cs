using APBD_ZADANIA_Z2.Registers;

namespace APBD_ZADANIA_Z2.Commands;

public class GenerateSummary : ICommand
{
    private readonly RentalRegistry _rentalRegistry;

    public GenerateSummary()
    {
        _rentalRegistry = RentalRegistry.GetInstance();
    }

    public void Execute()
    {
        Console.WriteLine(_rentalRegistry.RentalTableHeader);
        _rentalRegistry.GetAllRentals().ForEach(Console.WriteLine);
    }
}