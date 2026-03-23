namespace APBD_ZADANIA_Z2.devices;

public class Smartphone(int id, string name, string model, int numberOfCameras, string cpu)
    : Device(id, name, model, DeviceStatus.InStorage)
{
    public int NumberOfCameras { get; set; } = numberOfCameras;
    public string Cpu { get; set; } = cpu;
}