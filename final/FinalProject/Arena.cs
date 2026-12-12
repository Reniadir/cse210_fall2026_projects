using System.Globalization;
using System.Transactions;

class Arena
{
    private List<Gladiator> Gladiators = new List<Gladiator>();
    private List<Enemy> Enemies = new List<Enemy>();
    private Menu myMenu = new Menu();
    private Gladiator currentChamp;
    private Enemy currentEnemy;

    public Arena() // (int hp, int ac, int attackMod, int saveMod, string desc, int netDC)
    {
        Retiarius myRetiarius = new Retiarius(30, 12, 5, 5, "Fast, unarmored fighter using a net, trident, and dagger.", 15);
        Gladiators.Add(myRetiarius);
        Thraex myThraex = new Thraex(30, 14, 7, 5, "Small shield and curved sword made to hook around defenses.", 10);
        Gladiators.Add(myThraex);
        Secutor mySecutor = new Secutor(30, 16, 5, 5, "Smooth, rounded helmet, with a heavy shield and sword.", 12);
        Gladiators.Add(mySecutor);
        Hoplomachus myHoplomachus = new Hoplomachus(30, 14, 4, 5, "Greek-style fighter using a spear, dagger, and small round shield.", 12);
        Gladiators.Add(myHoplomachus);
        Provocator myProvocator = new Provocator(30, 18, 5, 5, "Standard Roman soldier gear—breastplate, medium shield, and short sword.", 12);
        Gladiators.Add(myProvocator);
        Dimachaerus myDimachaerus = new Dimachaerus(30, 12, 5, 5, "Dual-wielder fighting with two daggers and no shield.", 10);
        Gladiators.Add(myDimachaerus);
        Gladiatrix  myGladiatrix = new Gladiatrix(30, 13, 7, 5, "Female fighter with a shield and short sword.", 14);
        Gladiators.Add(myGladiatrix);

        Tiger myTiger = new Tiger(30, 10, 3);
        Enemies.Add(myTiger);
        Bear myBear = new Bear(30, 10, 4);
        Enemies.Add(myBear);
        GladiatorEnemy myGladiator = new GladiatorEnemy(30, 14, 5);
        Enemies.Add(myGladiator);
        Rhino myRhino = new Rhino(30, 12, 4);
        Enemies.Add(myRhino);
    }
    public void ResetALL()
    {
        foreach (Gladiator g in Gladiators)
        {
            g.Reset();
        }
        foreach (Enemy e in Enemies)
        {
            e.Reset();
        }   
    }
    public void FightBattle()
    {
        Random rnd = new Random();
        foreach (Gladiator g in Gladiators)
        {
            Console.WriteLine($"{g.GetType()}: {g.Desc}");
        }
        Console.WriteLine("\nPress any key to choose your gladiator...");
        Console.ReadKey(true);
        Console.Clear();

        int chooseChamp = myMenu.GladiatorMenu();
        currentChamp = Gladiators[chooseChamp];
        Console.Clear();
        int chooseEnemy = myMenu.EnemyMenu();
        currentEnemy = Enemies[chooseEnemy];
        Console.Clear();
        while (currentChamp.HP > 0 && currentEnemy.HP > 0)
        {
            if (currentEnemy.HP <= 0 )
            {
                break;
            }
            if (currentChamp.HP <= 0 )
            {
                break;
            }
            if (currentChamp.Yourturn)
            {
                Console.WriteLine($"{currentChamp.GetType()} HP: {currentChamp.HP} || {currentEnemy.GetType()} HP: {currentEnemy.HP}");
                int action = myMenu.AttackMenu();
                Console.Clear();
                if      (action == 1)
                {
                    currentChamp.Attack(currentEnemy);
                }
                else if (action == 2)  
                {
                    currentChamp.SkipEnemy("You deftly dodge out of the way of the next attack.");
                }
                else if (action == 3)
                {
                    currentChamp.GainUpperHand(currentEnemy);
                }
                else if (action == 4)
                {
                    currentChamp.TakeDamage(100);
                    break;
                }
                else
                {
                    Console.WriteLine("Invalid Input: You lost your turn.");
                }
                Countdown(5);
                Console.Clear();
            }
            else
            {
                Console.Clear();
                Console.WriteLine("Your Enemy makes its move!");
                int enemyAction = rnd.Next(1, 3);
                if      (enemyAction == 1 && currentEnemy.AttackPrepMod)
                {
                    currentEnemy.Attack(currentChamp);
                    currentEnemy.resetPrepare();
                }
                else if (enemyAction == 1 && currentEnemy.AttackPrepMod == false) 
                {
                    currentEnemy.Prepare();
                }
                else if (enemyAction == 2)
                {
                    currentEnemy.Attack(currentChamp);
                }
                currentChamp.NextTurn();
                Countdown(5);
                Console.Clear();
            }
        }
        if (currentChamp.HP <= 0)
        {
            Console.WriteLine("You died! Welcome to the next life!");
        }
        else if (currentEnemy.HP <= 0)
        {
            Console.WriteLine("You Won! The Glory is yours!");
        }
        Countdown(5);
        
    }
    public void Countdown(int count)
    {
        Console.CursorVisible = false;
        Console.WriteLine();
        string spinnerAnimation = ".oO080Oo.";
        int index = 0;
        DateTime endTime = DateTime.Now.AddSeconds(count);
        while (DateTime.Now < endTime)
        {
            Console.Write($"{spinnerAnimation[index++ % spinnerAnimation.Length]}");
            Console.Write("\b");
            Thread.Sleep(300);
        }
        Console.CursorVisible = true;
    }

}