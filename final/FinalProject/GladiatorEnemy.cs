class GladiatorEnemy : Enemy
{
    public GladiatorEnemy(int hp, int ac, int save) : base (hp, ac, save){}
    Dice d20 = new Dice(20);
    Dice d6 = new Dice(6);
    public override void Attack(Gladiator g)
    {
        int mod = 0;
        if (AttackPrepMod)
        {
            mod = 5;
        }
        Console.WriteLine("The Gladiator Prepares his sword to strke!");
        int attackRoll = d20.Roll() +2 +mod;
        int damage = d6.Roll() +4;
        if (attackRoll == 20)
        {
            damage += damage;
            Console.WriteLine($"The Gladiator critically hit! It deals: {damage} damage");
            g.TakeDamage(damage);
        }
        else if (attackRoll >= g.AC)
        {
            Console.WriteLine($"The Gladiator hit! It deals: {damage} damage");
            g.TakeDamage(damage);
        }
        else
        {
            Console.WriteLine("The Gladiator Misses!");
        }
        resetPrepare();

    }
}