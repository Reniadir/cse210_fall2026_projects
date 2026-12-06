class Retiarius : Gladiator
{
    private bool _netCatch;
    private int _netDC;
    Dice d20 = new Dice(20);
    public Retiarius(int hp, int ac, int attackMod, int saveMod, string desc, int netDC)
    : base (hp, ac, attackMod, saveMod, desc)
    {
        _netCatch = false;
        _netDC = netDC;
    }
    public void ThrowNet(Enemy enemy)
    {
        int diceOutput = d20.Roll() + enemy.GetSave();
        if (diceOutput >= _netDC)
        {
            
        }
    }
    public override void Defend()
    {
        
    }
    public override void Attack()
    {
        
    }
}