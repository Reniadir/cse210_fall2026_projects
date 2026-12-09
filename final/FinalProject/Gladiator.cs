abstract class Gladiator
{
    int _HP;
    int _AC;
    int _attackMod;
    int _saveMod;
    string _desc;
    bool _yourTurn;

    public int HP => _HP;
    public int AC => _AC;
    public int AttackMod => _attackMod;
    public int SaveMod => _saveMod;
    public string Desc => _desc; 
    public bool Yourturn => _yourTurn;
    
    public Gladiator(int hp, int ac, int attack, int save, string desc)
    {
        _HP = hp;
        _AC = ac;
        _attackMod = attack;
        _saveMod = save;
        _desc = desc;
        _yourTurn = true;
    }
    public Gladiator()
    {
        _HP = 10;
        _AC = 10;
        _attackMod = 0;
        _saveMod = 0;
        _desc = "";
        _yourTurn = true;
    }
    public bool Checkturn()
    {
        return _yourTurn;
    }
    public void SkipTurn(string str)
    {
        Console.WriteLine(str);
        _yourTurn = false;
    }
    public void SkipEnemy(string str)
    {
        Console.WriteLine(str);
        _yourTurn = true;
    }
    public void NextTurn()
    {
        if (_yourTurn)
        {
            _yourTurn = false;
        }
        else
        {
            _yourTurn = true;
        }
    }
    public void Die()
    {
        _HP = 0;
    }
    public void TakeDamage(int damage)
    {
        _HP -= damage;
    }
    public void Reset()
    {
        _HP = 30;
    }
    public abstract void Defend();
    public abstract void Attack(Enemy e);
    public abstract void GainUpperHand(Enemy e);
}