using System;
    class Field_basics
    {
    //static methods are called by using class name
    static string Name = "hari";
    static int Age = 19;
    static void callingname(string Name) 
    {
        Console.WriteLine(Name);
    
    }
    static void Main()
    {
        string name = Field_basics.Name;
        Console.WriteLine(name);
        int age = Field_basics.Age;
        Console.WriteLine(age);


        //now calling a static method using a class name
        Field_basics.callingname(name);


    
    }


    }

