namespace PhoneAbstractedSystem.Models;
public abstract class Smartphone
{
      public string Number { get; set; } = string.Empty;
      public string Model { get; set; } = string.Empty;
      public string IMEI { get; set; } = string.Empty;
      public int Memory { get; set; }
      public void Start()
      {}
      public void ReceiveCalls()
      {}
      public abstract void InstallApp(string name);
}
