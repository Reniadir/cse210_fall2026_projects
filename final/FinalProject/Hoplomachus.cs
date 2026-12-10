class Hoplomachus : Gladiator // Greek-style fighter using a spear, dagger, and small round shield.
{
    private int _TripDC;
    Dice d20 = new Dice(20);
    Dice d8 = new Dice(6);
    Dice d4 = new Dice(4);
    public Hoplomachus(int hp, int ac, int attackMod, int saveMod, string desc, int dc)
    : base (hp, ac, attackMod, saveMod, desc)
    {
        _TripDC = dc;
    }
    public override void GainUpperHand(Enemy e)
    {

        Console.WriteLine($"You sweep your spear at the {e.GetType()} trying to trip them...");
        int save = d20.Roll() + e.SaveMod;
        if (save >= _TripDC)
        {
            Console.WriteLine($"The {e.GetType()} managed to avoid your spear");
            NextTurn();
        }
        else if (save < _TripDC)
        {
            Console.WriteLine($"You manage to trip the {e.GetType()} and kocked them to the ground!");
            Console.WriteLine("Taking advantage of this opportunity you...");
            Attack(e);
            if (e.HP > 0)
            {
                SkipEnemy("While your enemy gets up you have another opportunity!");
            }
        }
    }
    public override void Defend()
    {
        
    }
    public override void Attack(Enemy e)
    {
        Console.WriteLine("You prepare your Spear and Dagger to strike!");
        int attackRoll = d20.Roll() + AttackMod;
        int damage = d8.Roll() +2;
        if (attackRoll == 20)
        {
            damage += damage;
            Console.WriteLine($"You critically hit With your spear! It deals: {damage} damage");
            e.TakeDamage(damage);
        }
        else if (attackRoll >= e.AC)
        {
            Console.WriteLine($"You hit with your spear! It deals: {damage} damage");
            e.TakeDamage(damage);
        }
        else
        {
            Console.WriteLine("You Miss with your spear!");
        }
        damage = d4.Roll() +2;
        if (attackRoll == 20)
        {
            damage += damage;
            Console.WriteLine($"You critically hit eith your Dagger! It deals: {damage} damage");
            e.TakeDamage(damage);
        }
        else if (attackRoll >= e.AC)
        {
            Console.WriteLine($"You hit with your dagger! It deals: {damage} damage");
            e.TakeDamage(damage);
        }
        else
        {
            Console.WriteLine("You miss with your dagger!");
        }
        NextTurn();
    }
}