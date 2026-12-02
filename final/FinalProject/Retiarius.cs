class Retiarius : Gladiator
{
    private bool _netCatch;
    private int _netDC;
    public Retiarius(int hp, int ac, int attackMod, int saveMod, string desc, int netDC)
    : base (hp, ac, attackMod, saveMod, desc)
    {
        _netCatch = false;
        _netDC = netDC;
    }
    public void ThrowNet()
    {
        
    }
    public override void Defend()
    {
        
    }
    public override void Attack()
    {
        
    }
}