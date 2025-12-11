using System;



    class PropertiesDEmo
    {
    string Name = "kalki";
    static string Age = "2985";
    string collection { get; set; }
    string Ticket { get; set; }

    string seatnumber { get; set; }



    static void Main()
    {
        PropertiesDEmo properties = new PropertiesDEmo();

        properties.Ticket = "1200";

        properties.seatnumber = "12345";


        Console.WriteLine(properties.seatnumber);
        Console.WriteLine(properties.Name);
        Console.WriteLine(PropertiesDEmo.Age);

    }

    }

