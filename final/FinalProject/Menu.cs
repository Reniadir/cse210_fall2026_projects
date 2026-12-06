class Menu
{
    public int DisplayMenu()
    {
        Console.WriteLine("Would you like to play 1 = yes 2 = no.");
        int input = int.Parse(Console.ReadLine());
        return input;
    }
    public int GladiatorMenu()
    {
        return 0;
    }
    public int EnemyMenu()
    {
        return 0;
    }

}