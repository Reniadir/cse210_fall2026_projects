abstract class Enemy
{
    private int _HP;
    private int _AC;
    private int _save;
    private bool _attackPrepMod;
    public Enemy(int hp, int ac, int save)
    {
        _HP = hp;
        _AC = ac;
        _save = save;
        _attackPrepMod = false;
    }
    public void Prepare()
    {
        _attackPrepMod = true;
    }
    public abstract void Attack();
}