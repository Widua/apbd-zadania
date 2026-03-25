using APBD_ZADANIA_Z2.devices;

namespace APBD_ZADANIA_Z2.Registers;

public class DeviceRegistry
{
    private static DeviceRegistry? _instance;
    private readonly List<Device> _devices;

    private DeviceRegistry()
    {
        _devices = new List<Device>();
    }

    public static DeviceRegistry GetInstance()
    {
        if (_instance == null) _instance = new DeviceRegistry();

        return _instance;
    }

    public void AddDevice(Device device)
    {
        _devices.Add(device);
    }

    public List<Device> GetDevicesByStatus(DeviceStatus status)
    {
        var result = new List<Device>();
        foreach (var device in _devices)
            if (device.Status == status)
                result.Add(device);
        return result;
    }

    public Device? GetDeviceById(int id)
    {
        foreach (var device in _devices)
            if (device.Id == id)
                return device;
        return null;
    }

    public int GenerateId()
    {
        return !_devices.Any() ? 1 : _devices.Select(x => x.Id).Max() + 1;
    }
}