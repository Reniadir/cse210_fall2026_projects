class Retiarius : Gladiator
{
    private int _netDC;
    Dice d20 = new Dice(20);
    Dice d8 = new Dice(8);
    public Retiarius(int hp, int ac, int attackMod, int saveMod, string desc, int netDC)
    : base (hp, ac, attackMod, saveMod, desc)
    {
        _netDC = netDC;
    }
    public override void GainUpperHand(Enemy e)
    {
        Console.WriteLine("You grab your net and throw it...");
        int save = d20.Roll() + e.SaveMod;
        if (save >= _netDC)
        {
            Console.WriteLine($"The {e.GetType()} managed to avoid your net");
            NextTurn();
        }
        else if (save < _netDC)
        {
            Console.WriteLine($"You manage to wrap the net around the {e.GetType()}!");
            Console.WriteLine("Taking advantage of this opportunity you...");
            Attack(e);
            if (e.HP > 0)
            {
                SkipEnemy("While your enemy escapes you have another opportunity!");
            }
        }
    }
    public override void Defend()
    {
        
    }
    public override void Attack(Enemy e)
    {
        Console.WriteLine("You prepare your trident to strike!");
        int attackRoll = d20.Roll() + AttackMod;
        int damage = d8.Roll() +2;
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