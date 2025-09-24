namespace PhoneAbstractedSystem.Models;

public class Iphone : Smartphone
{
  public Iphone(string v1, string v2, string v3, int v4)
  {
    V1 = v1;
    V2 = v2;
    V3 = v3;
    V4 = v4;
  }

  public string V1 { get; }
  public string V2 { get; }
  public string V3 { get; }
  public int V4 { get; }

  public override void InstallApp(string name)
    {
        System.Console.WriteLine($"Installing {name} app on Iphone");
    }
}