using System;
//tapsiriq 1
class Website
{
    public string Name { get; set; }
    public string Path { get; set; }
    public string Description { get; set; }
    public string IP { get; set; }

    public void Input()
    {
        Console.Write("Saytin adi: ");
        Name = Console.ReadLine();

        Console.Write("Path: ");
        Path = Console.ReadLine();

        Console.Write("Tesvir: ");
        Description = Console.ReadLine();

        Console.Write("IP unvani: ");
        IP = Console.ReadLine();
    }

    public void Show()
    {
        Console.WriteLine("\nSayt melumatlari");
        Console.WriteLine("Adi: " + Name);
        Console.WriteLine("Path: " + Path);
        Console.WriteLine("Tesvir: " + Description);
        Console.WriteLine("IP: " + IP);
    }
}

class Program
{
    static void Main()
    {
        Website site = new Website();

        site.Input();
        site.Show();

        Console.WriteLine("\nSaytin adi: " + site.Name);

        site.Name = "Google";

        Console.WriteLine("\nDeyisdirilmis ad: " + site.Name);
    }
}

//using System;
////tapsiriq2
//class Magazine
//{
//    public string Name { get; set; }
//    public int Year { get; set; }
//    public string Info { get; set; }
//    public string Phone { get; set; }
//    public string Email { get; set; }

//    public void Input()
//    {
//        Console.Write("Jurnalin adi: ");
//        Name = Console.ReadLine();

//        Console.Write("Yaranma ili: ");
//        Year = Convert.ToInt32(Console.ReadLine());

//        Console.Write("Melumat: ");
//        Info = Console.ReadLine();

//        Console.Write("Telefon: ");
//        Phone = Console.ReadLine();

//        Console.Write("E-poct: ");
//        Email = Console.ReadLine();
//    }

//    public void Show()
//    {
//        Console.WriteLine("\nJurnal melumatlari");
//        Console.WriteLine("Adi: " + Name);
//        Console.WriteLine("Yaranma ili: " + Year);
//        Console.WriteLine("Melumat: " + Info);
//        Console.WriteLine("Telefon: " + Phone);
//        Console.WriteLine("E-poct: " + Email);
//    }
//}

//class Program
//{
//    static void Main()
//    {
//        Magazine magazine = new Magazine();

//        magazine.Input();
//        magazine.Show();

//        Console.WriteLine("\nJurnalin adi: " + magazine.Name);

//        magazine.Name = "National Geographic";

//        Console.WriteLine("\nDeyisdirilmis ad: " + magazine.Name);
//    }
//}