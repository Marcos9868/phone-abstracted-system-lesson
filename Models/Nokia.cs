using PhoneAbstractedSystem.Models;

namespace PhoneAbstractedSystem.Numbers;

public class Nokia : Smartphone
{
  public Nokia(string number, string model, string imei, int memory)
  {
    Number = number;
    Model = model;
    IMEI = imei;
    Memory = memory;
  }

  public new string Number { get; } = string.Empty;
  public new string Model { get; } = string.Empty;
  public new string IMEI { get; } = string.Empty;
  public new int Memory { get; }

  public override void InstallApp(string name)
  {
    Console.WriteLine($"Installing {name} app on Nokia");
  }
}
