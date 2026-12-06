using System;

class Program
{
    static void Main(string[] args)
    {
        menu myMenu = new menu();
        Console.WriteLine("Welcoem to the Arena simulator!");
        input = 0;
        while (input != 2)
        {
            input = myMenu.DisplayMenu();
        }

        
    }
}