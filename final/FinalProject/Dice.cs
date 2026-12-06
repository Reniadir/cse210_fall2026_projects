using System.Xml;

class Dice
{
    private int _sides;
    public Dice(int sides)
    {
        _sides = sides;
    }
    public int Roll()
    {
        return Random.Shared.Next(1,_sides);
    }
}