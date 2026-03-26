using APBD_ZADANIA_Z2.rental;

namespace APBD_ZADANIA_Z2.Registers;

public class RentalRegistry
{
    private static RentalRegistry? _instance;
    private readonly List<Rental> _rentals;
    public readonly string RentalTableHeader = "ID | UserID | DeviceId | StartDate | EndDate | ReturnDate | Cost";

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

    public List<Rental> GetAllRentals()
    {
        return _rentals;
    }

    public void AddRental(Rental rental)
    {
        var index = _rentals.FindIndex(d => d.Id == rental.Id);

        if (index >= 0)
            _rentals[index] = rental;
        else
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

    public List<Rental> GetActiveRentals()
    {
        var result = new List<Rental>();
        foreach (var rental in _rentals)
            if (rental.ReturnDate == null)
                result.Add(rental);

        return result;
    }

    public Rental? GetRentalById(int id)
    {
        foreach (var rental in _rentals)
            if (rental.Id == id)
                return rental;

        return null;
    }

    public int GenerateId()
    {
        return !_rentals.Any() ? 1 : _rentals.Select(x => x.Id).Max() + 1;
    }
}