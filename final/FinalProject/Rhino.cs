class Rhino : Enemy
{
    public Rhino(int hp, int ac, int save) : base (hp, ac, save){}
    Dice d20 = new Dice(20);
    Dice d12 = new Dice(12);
    public override void Attack(Gladiator g)
    {
        int mod = 0;
        if (AttackPrepMod)
        {
            mod = 5;
        }
        Console.WriteLine("The rhino steps back and prepares to charge!");
        int attackRoll = d20.Roll() +4 +mod;
        int damage = d12.Roll() +2;
        if (attackRoll == 20 || attackRoll == 19)
        {
            damage += damage +4;
            Console.WriteLine($"The Rhino impales you with its horn critically hitting! It deals: {damage} damage.");
            g.TakeDamage(damage);

        }
        else if (attackRoll >= g.AC)
        {
            Console.WriteLine($"The rhino hit knocking you into the air and dealing: {damage} damage");
            g.TakeDamage(damage);
            if (g.HP > 0)
            {
                Console.WriteLine("While you Get back to your feet the Rhino gets another move.");
                g.NextTurn();
            }
        }
        else
        {
            Console.WriteLine("The rhino charged right past you!");
        }
        resetPrepare();

    }
}