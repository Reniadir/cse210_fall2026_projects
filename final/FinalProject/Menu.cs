class Menu
{
    public int DisplayMenu()
    {
        Console.WriteLine("Would you like to play");
        Console.WriteLine("1. Yes");
        Console.WriteLine("2. No");
        int input = int.Parse(Console.ReadLine());
        return input;
    }
    public int GladiatorMenu()
    {
        Console.WriteLine("Choose your Champion!");
        Console.WriteLine("1. Retiarius");
        int input = int.Parse(Console.ReadLine()) -1;
        return input;
    }
    public int EnemyMenu()
    {
        Console.WriteLine("Choose your Opponent!");
        Console.WriteLine("1. Tiger");
        int input = int.Parse(Console.ReadLine()) -1;
        return input;
    }
    public int AttackMenu()
    {
        Console.WriteLine("Your enemy looms before you what do you do?");
        Console.WriteLine("1. Attack");
        Console.WriteLine("2. Dodge");
        Console.WriteLine("3. Gain an UpperHand");
        Console.WriteLine("4. Give in");
        int action = int.Parse(Console.ReadLine());
        return action;
    }

}