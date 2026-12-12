class Tiger : Enemy
{
    public Tiger(int hp, int ac, int save) : base (hp, ac, save){}
    Dice d20 = new Dice(20);
    Dice d12 = new Dice(12);
    public override void Attack(Gladiator g)
    {
        int mod = 0;
        if (AttackPrepMod)
        {
            mod = 5;
        }
        Console.WriteLine("The tiger retreats to its hind legs and pounces!");
        int attackRoll = d20.Roll() +2 +mod;
        int damage = d12.Roll() +2;
        if (attackRoll == 20)
        {
            damage += damage;
            Console.WriteLine($"The tiger critically hit! It deals: {damage} damage");
            g.TakeDamage(damage);
        }
        else if (attackRoll >= g.AC)
        {
            Console.WriteLine($"The tiger hit! It deals: {damage} damage");
            g.TakeDamage(damage);
        }
        else
        {
            Console.WriteLine("The tiger Misses!");
        }
        resetPrepare();

    }
}