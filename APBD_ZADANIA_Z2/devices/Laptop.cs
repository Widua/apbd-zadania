namespace APBD_ZADANIA_Z2.devices;

public class Laptop(int id, string name, string model, string cpu, string ram)
    : Device(id, name, model, DeviceStatus.InStorage)
{
    public string Cpu { get; set; } = cpu;
    public string Ram { get; set; } = ram;
}