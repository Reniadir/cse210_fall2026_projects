using System;

class Program
{
    static void Main(string[] args)
    {
        Menu myMenu = new Menu();
        Console.WriteLine("Welcoem to the Arena simulator!");
        int input = 0;
        while (input != 2)
        {
            input = myMenu.DisplayMenu();
        }

        
    }
}