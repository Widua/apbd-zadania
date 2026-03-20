namespace APBD_ZADANIA_Z2.devices;

public abstract class Device(string name, string model,DeviceStatus devStatus)
{
    public string Name { get; set; } = name;
    public string Model { get; set; } = model;
    public Guid Id { get; set; } = Guid.CreateVersion7();
    public DeviceStatus Status { get; set; } = devStatus;
}