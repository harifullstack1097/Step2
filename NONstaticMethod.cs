using System;
    class NONstaticMethod
    {
    string name = "Rajkumar";

    //defult constructer you need not to call
    public NONstaticMethod() 
    {
        Console.WriteLine("constructer");
        
    }

    // one parameter constructer
    public NONstaticMethod(string name)
    {
        this.name = name;
        Console.WriteLine($"my name is {name}");
    }
    
    public void Show(string age)
    {
        Console.WriteLine($"my age is {age} ");
        Console.WriteLine("NON-static method from show method");
    }





    public static void Main() 
    {
        Console.WriteLine("This is non static method");
        NONstaticMethod nstaticMethod = new NONstaticMethod("hai");
        nstaticMethod.Show("19");

       
        
        


    }
    }

