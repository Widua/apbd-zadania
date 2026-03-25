using APBD_ZADANIA_Z2.devices;
using APBD_ZADANIA_Z2.Registers;

namespace APBD_ZADANIA_Z2.Commands;

public class RegisterDevice : ICommand
{
    private readonly DeviceRegistry _registry;

    public RegisterDevice()
    {
        _registry = DeviceRegistry.GetInstance();
    }

    public void Execute()
    {
        Console.WriteLine("Podaj nazwę urządzenia: ");
        var name = Console.ReadLine()?.Trim();

        if (name == null)
        {
            Console.WriteLine("Musisz podać nazwę");
            return;
        }

        Console.WriteLine("Podaj model urządzenia: ");
        var model = Console.ReadLine()?.Trim();

        if (model == null)
        {
            Console.WriteLine("Musisz podać model");
            return;
        }

        Console.WriteLine("Podaj typ urządzenia: ");
        Console.WriteLine("[1] Laptop");
        Console.WriteLine("[2] Projektor");
        Console.WriteLine("[3] Smartfon");
        var type = Console.ReadLine()?.Trim();
        Device dev = null;
        switch (type)
        {
            case "1":
            {
                dev = RegisterLaptop(name, model);
                break;
            }

            case "2":
            {
                dev = RegisterProjector(name, model);
                break;
            }
            case "3":
            {
                dev = RegisterSmartphone(name, model);
                break;
            }
            default:
            {
                Console.WriteLine("Nie istnieje.");
                return;
            }
        }

        if (dev == null) return;
        _registry.AddDevice(dev);
        Console.WriteLine($"Dodano nowe urządzenie: {dev}");
    }

    private Device? RegisterSmartphone(string name, string model)
    {
        Console.WriteLine("Podaj model CPU w smartfonie");
        var CPUmodel = Console.ReadLine()?.Trim();
        if (CPUmodel == null)
        {
            Console.WriteLine("Smartfon musi mieć procesor");
            return null;
        }

        Console.WriteLine("Podaj ilość kamer w smartfonie");
        var numOfCameras = Console.ReadLine();
        if (!int.TryParse(numOfCameras, out var intNumOfCameras))
        {
            Console.WriteLine("Musisz podać ilosć kamer w smartfonie");
            return null;
        }

        var id = _registry.GenerateId();

        return new Smartphone(id, name, model, intNumOfCameras, CPUmodel);
    }

    private Device? RegisterProjector(string name, string model)
    {
        Console.WriteLine("Ile megapixeli ma projektor? ");
        var mgpx = Console.ReadLine();
        if (!int.TryParse(mgpx, out var mgpxInt))
        {
            Console.WriteLine("Musisz podać ile megapixeli ma projektor");
            return null;
        }

        Console.WriteLine("Podaj wspierane wyjścia, rozdziel je przecinkiem");
        var supportedOutputs = Console.ReadLine()?.Trim().Split(",");
        if (supportedOutputs == null)
        {
            Console.WriteLine("Projektor musi wspierać chociaż jedno wyjście");
            return null;
        }

        var id = _registry.GenerateId();

        return new Projector(id, name, model, mgpxInt, supportedOutputs);
    }

    private Device? RegisterLaptop(string name, string model)
    {
        Console.WriteLine("Podaj model procesora");
        var cpu = Console.ReadLine();
        if (cpu == null)
        {
            Console.WriteLine("Musisz podać model procesora");
            return null;
        }

        Console.WriteLine("Podaj ram");
        var ram = Console.ReadLine();
        if (ram == null)
        {
            Console.WriteLine("Musisz podać RAM");
            return null;
        }

        var id = _registry.GenerateId();

        return new Laptop(id, name, model, cpu, ram);
    }
}