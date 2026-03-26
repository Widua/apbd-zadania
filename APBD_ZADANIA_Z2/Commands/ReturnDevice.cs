using APBD_ZADANIA_Z2.Registers;

namespace APBD_ZADANIA_Z2.Commands;

public class ReturnDevice : ICommand
{
    private readonly RentalRegistry _rentalRegistry;

    public ReturnDevice()
    {
        _rentalRegistry = RentalRegistry.GetInstance();
    }

    public void Execute()
    {
        Console.WriteLine("Wybierz wypozyczenie do zwrotu");
        Console.WriteLine("ID | UserID | DeviceId | StartDate | EndDate | ReturnDate | Cost");
        _rentalRegistry.GetActiveRentals().ForEach(Console.WriteLine);

        var rentalIdStr = Console.ReadLine();

        if (!int.TryParse(rentalIdStr, out var rentalId)) Console.WriteLine("Podaj inta");
        var rental = _rentalRegistry.GetRentalById(rentalId);

        if (rental == null)
        {
            Console.WriteLine("Rental does not exist");
            return;
        }

        if (rental.ReturnDate != null)
        {
            Console.WriteLine("Rental isn't active");
            return;
        }

        var rentCost = rental.Cost;
        if (rental.EndDate < DateTime.Now)
        {
            var delay = DateTime.Now - rental.EndDate;
            var delayDays = delay.Days;
            var lateCostPerDay = _rentalRegistry.ExpireCostPerDay;
            if (delayDays > 0) rentCost += delayDays * lateCostPerDay;
        }

        rental.ReturnDate = DateTime.Now;
        Console.WriteLine($"Total cost of rental is: {rentCost}");
        _rentalRegistry.AddRental(rental);
    }
}