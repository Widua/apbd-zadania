namespace APBD_ZADANIA_Z2.devices;

public abstract class Device(int id, string name, string model, DeviceStatus devStatus)
{
    public string Name { get; set; } = name;
    public string Model { get; set; } = model;
    public int Id { get; set; } = id;
    public DeviceStatus Status { get; set; } = devStatus;

    public override string ToString()
    {
        return $"[{Id}] {Name} {Model} {Status}";
    }
}