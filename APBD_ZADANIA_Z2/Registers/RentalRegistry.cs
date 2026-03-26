using APBD_ZADANIA_Z2.rental;

namespace APBD_ZADANIA_Z2.Registers;

public class RentalRegistry
{
    private static RentalRegistry? _instance;
    private readonly List<Rental> _rentals;

    private RentalRegistry()
    {
        _rentals = new List<Rental>();
        ExpireCostPerDay = 2;
    }

    public int ExpireCostPerDay { get; set; }

    public static RentalRegistry GetInstance()
    {
        if (_instance == null) _instance = new RentalRegistry();

        return _instance;
    }

    public void AddRental(Rental rental)
    {
        _rentals.Add(rental);
    }

    public List<Rental> GetRentalByUserId(int userId)
    {
        var result = new List<Rental>();

        foreach (var rental in _rentals)
            if (rental.UserId == userId)
                result.Add(rental);

        return result;
    }

    public List<Rental> GetExpiredRentals()
    {
        var result = new List<Rental>();

        foreach (var rental in _rentals)
            if (rental.EndDate < DateTime.Now)
                result.Add(rental);

        return result;
    }

    public int GenerateId()
    {
        return !_rentals.Any() ? 1 : _rentals.Select(x => x.Id).Max() + 1;
    }
}