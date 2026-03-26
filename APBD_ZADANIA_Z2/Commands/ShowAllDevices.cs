using APBD_ZADANIA_Z2.Registers;

namespace APBD_ZADANIA_Z2.Commands;

public class ShowAllDevices : ICommand
{
    private readonly DeviceRegistry _deviceRegistry;

    public ShowAllDevices()
    {
        _deviceRegistry = DeviceRegistry.GetInstance();
    }

    public void Execute()
    {
        Console.WriteLine(_deviceRegistry.DevicesTableHeader);
        var devices = _deviceRegistry.GetAllDevices();
        foreach (var device in devices) Console.WriteLine(device);
    }
}