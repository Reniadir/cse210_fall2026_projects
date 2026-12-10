using System;
using System.ComponentModel;

class Program
{    
    static void Main(string[] args)
    {
        Console.Clear();
        Menu myMenu = new Menu();
        Arena colosseum = new Arena();
        Console.WriteLine("Welcome to the Gladiator Battle Simulator!");
        int input = 0;
        while (input != 2)
        {
            Console.WriteLine("You find yourself at the entrance of the Colloseum.");
            input = myMenu.DisplayMenu();
            Console.Clear();
            if (input == 1)
            {
                colosseum.FightBattle();
            }
            else if (input == 2)
            {
                break;
            }
            else
            {
                Console.WriteLine("Please Enter  valid input.");
            }
            Console.Clear();
            colosseum.ResetALL();
        }
        Console.WriteLine("Thanks for Playing. Next time you wont escape the Colosseum alive...");
    }
}