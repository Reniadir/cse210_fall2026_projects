abstract class Enemy
{
    private int _HP;
    private int _AC;
    private int _saveMod;
    private bool _attackPrepMod;
    public int HP => _HP;
    public int AC => _AC;
    public int SaveMod => _saveMod;
    public bool AttackPrepMod => _attackPrepMod;
    public Enemy(int hp, int ac, int save)
    {
        _HP = hp;
        _AC = ac;
        _saveMod = save;
        _attackPrepMod = false;
    }
    public void Prepare()
    {
        Console.WriteLine($"The {GetType()} Takes a moment to prepare its next attack");
        _attackPrepMod = true;
    }
    public void resetPrepare()
    {
        _attackPrepMod = false;
    }
    public void TakeDamage(int damage)
    {
        _HP -= damage;
    }
    public void Reset()
    {
        _HP = 20;
    }
    public abstract void Attack(Gladiator g);
}