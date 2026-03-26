using APBD_ZADANIA_Z2.devices;
using APBD_ZADANIA_Z2.Registers;

namespace APBD_ZADANIA_Z2.Commands;

public class MakeDeviceUnavailable : ICommand
{
    private readonly DeviceRegistry _deviceRegistry;

    public MakeDeviceUnavailable()
    {
        _deviceRegistry = DeviceRegistry.GetInstance();
    }

    public void Execute()
    {
        var available = _deviceRegistry.GetDevicesByStatus(DeviceStatus.InStorage);
        if (available.Count == 0)
        {
            Console.WriteLine("Brak urządzeń");
            return;
        }

        Console.WriteLine(_deviceRegistry.DevicesTableHeader);
        Console.WriteLine("Wybierz urządzenie które przestaje być dostępne");
        foreach (var device in available) Console.WriteLine(device);

        var ix = Console.ReadLine();
        if (!int.TryParse(ix, out var index))
        {
            Console.WriteLine("Musisz podać liczbę!");
            return;
        }

        var dev = _deviceRegistry.GetDeviceById(index);
        if (dev == null)
        {
            Console.WriteLine("Urządzenie nie istnieje!");
            return;
        }

        dev.Status = DeviceStatus.Unavailable;
        _deviceRegistry.AddDevice(dev);
    }
}