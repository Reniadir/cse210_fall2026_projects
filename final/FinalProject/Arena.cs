class Arena
{
    private List<Gladiator> Gladiators;
    private List<Enemy> Enemies;
    private Menu myMenu;

    Arena()
    {
        Retiarius myRetiarius = new Retiarius(20, 13, 5, 5, "", 4);
        Gladiators.Add(myRetiarius);
    }
    public void FightBattle()
    {
        int input = myMenu.GladiatorMenu();
        //Finish

    }
    public void CountDown()
    {
        //Finish
    }

}