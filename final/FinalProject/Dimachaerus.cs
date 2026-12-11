class Dimachaerus  : Gladiator // Dual-wielder fighting with two daggers and no shield.
{
    private int _TripDC;
    Dice d20 = new Dice(20);
    Dice d6 = new Dice(6);
    public Dimachaerus(int hp, int ac, int attackMod, int saveMod, string desc, int dc)
    : base (hp, ac, attackMod, saveMod, desc)
    {
        _TripDC = dc;
    }
    public override void GainUpperHand(Enemy e)
    {

        Console.WriteLine($"You try to kick dirt up at the eyes of the {e.GetType()}...");
        int save = d20.Roll() + e.SaveMod;
        if (save >= _TripDC)
        {
            Console.WriteLine($"The {e.GetType()} managed to avoid the dust");
            NextTurn();
        }
        else if (save < _TripDC)
        {
            Console.WriteLine($"You manage to distract the {e.GetType()} momentarily!");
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
        Console.WriteLine("You prepare your daggers to strike!");
        int attackRoll = d20.Roll() + AttackMod;
        int damage = d6.Roll() +2;
        if (attackRoll == 20)
        {
            damage += damage;
            Console.WriteLine($"You critically hit! It deals: {damage} damage");
            e.TakeDamage(damage);
        }
        else if (attackRoll >= e.AC)
        {
            Console.WriteLine($"You hit! It deals: {damage} damage");
            e.TakeDamage(damage);
        }
        else
        {
            Console.WriteLine("You Miss!");
        }
        damage = d6.Roll() +2;
        if (attackRoll == 20)
        {
            damage += damage;
            Console.WriteLine($"You critically hit! It deals: {damage} damage");
            e.TakeDamage(damage);
        }
        else if (attackRoll >= e.AC)
        {
            Console.WriteLine($"You hit! It deals: {damage} damage");
            e.TakeDamage(damage);
        }
        else
        {
            Console.WriteLine("You Miss!");
        }
        NextTurn();
    }
}