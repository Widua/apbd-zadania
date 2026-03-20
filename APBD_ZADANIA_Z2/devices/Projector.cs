namespace APBD_ZADANIA_Z2.devices;

public class Projector(string name, string model, int megapixels, string[] supportedOutputs) : Device(name, model,DeviceStatus.InStorage)
{
    public int Megapixels { get; set; } = megapixels;
    public string[] SupportedOutputs { get; set; } = supportedOutputs;
}