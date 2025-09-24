using PhoneAbstractedSystem.Models;
using PhoneAbstractedSystem.Numbers;

System.Console.WriteLine("Nokia Phone: ");
Smartphone nokia = new Nokia("123456", "1200", "1234567890", 70);
nokia.Start();
nokia.InstallApp("Facebook");

System.Console.WriteLine("Iphone");
Smartphone iphone = new Iphone("09876", "9933", "0987654321", 40);
iphone.Start();
iphone.InstallApp("Whatsapp");