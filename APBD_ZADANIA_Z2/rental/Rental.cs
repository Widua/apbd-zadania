namespace APBD_ZADANIA_Z2.rental;

public class Rental
{
    public int UserId { get; set; }
    public int DeviceId { get; set; }
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public DateTime ReturnDate { get; set; }
    public int Cost { get; set; }
}