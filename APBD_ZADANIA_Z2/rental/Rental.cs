namespace APBD_ZADANIA_Z2.rental;

public class Rental(int userId, int deviceId, int rentalId, DateTime startDate, DateTime endDate, int cost)
{
    public int UserId { get; set; } = userId;
    public int DeviceId { get; set; } = deviceId;
    public DateTime StartDate { get; set; } = startDate;
    public DateTime EndDate { get; set; } = endDate;
    public DateTime? ReturnDate { get; set; }
    public int Cost { get; set; } = cost;
    public int Id { get; set; } = rentalId;

    public override string ToString()
    {
        return $"[{Id}] | {UserId} | {DeviceId} | {StartDate} | {EndDate} | {ReturnDate} | {Cost}";
    }
}