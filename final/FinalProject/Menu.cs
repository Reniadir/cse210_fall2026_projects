class Menu
{
    public int DisplayMenu()
    {
        Console.WriteLine("Do you Enter?");
        Console.WriteLine("1. Yes");
        Console.WriteLine("2. No");
        int input = int.Parse(Console.ReadLine());
        return input;
    }
    public int GladiatorMenu()
    {
        Console.WriteLine("Who are you?");
        Console.WriteLine("1. Retiarius");
        Console.WriteLine("2. Thraex");
        Console.WriteLine("3. Secutor");
        Console.WriteLine("4. Hoplomachus");
        Console.WriteLine("5. Provocator");
        Console.WriteLine("6. Dimachaerus ");
        Console.WriteLine("7. Gladiatrix ");
        int input = int.Parse(Console.ReadLine()) -1;
        return input;
    }
    public int EnemyMenu()
    {
        Console.WriteLine("Who are you fighting?");
        Console.WriteLine("1. Tiger");
        Console.WriteLine("2. Bear");
        Console.WriteLine("3. Gladiator");
        Console.WriteLine("4. Rhino");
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