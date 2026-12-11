class Provocator : Gladiator // Standard Roman soldier gear—breastplate, medium shield, and short sword.
{
    private int _shieldBashDC;
    Dice d20 = new Dice(20);
    Dice d6 = new Dice(6);
    public Provocator(int hp, int ac, int attackMod, int saveMod, string desc, int dc)
    : base (hp, ac, attackMod, saveMod, desc)
    {
        _shieldBashDC = dc;
    }
    public override void GainUpperHand(Enemy e)
    {

        Console.WriteLine($"You bring your heavy shield in front of you and swing it at the {e.GetType()}...");
        int save = d20.Roll() + e.SaveMod;
        if (save >= _shieldBashDC)
        {
            Console.WriteLine($"The {e.GetType()} managed to avoid your shield bash");
            NextTurn();
        }
        else if (save < _shieldBashDC)
        {
            Console.WriteLine($"You manage to bash the {e.GetType()} and stun them!");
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
        Console.WriteLine("You prepare your short sword to strike!");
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
        NextTurn();
    }
}