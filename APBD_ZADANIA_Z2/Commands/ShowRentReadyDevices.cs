using APBD_ZADANIA_Z2.devices;
using APBD_ZADANIA_Z2.Registers;

namespace APBD_ZADANIA_Z2.Commands;

public class ShowRentReadyDevices : ICommand
{
    private readonly DeviceRegistry _deviceRegistry;

    public ShowRentReadyDevices()
    {
        _deviceRegistry = DeviceRegistry.GetInstance();
    }

    public void Execute()
    {
        var available = _deviceRegistry.GetDevicesByStatus(DeviceStatus.InStorage);
        Console.WriteLine(_deviceRegistry.DevicesTableHeader);
        foreach (var device in available) Console.WriteLine(device);
    }
}