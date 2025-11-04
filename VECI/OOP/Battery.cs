namespace OOP;

public class Battery
{
    private string _typ;
    private double _naboj;

    public Battery(string typ, double naboj)
    {
        _typ = typ;
        _naboj = naboj;
    }

    public void Naboj(int hodnota)
    {
        _naboj = hodnota;
        if (_naboj > 100)
        {
            Console.WriteLine("Baterka udělala prásk");
            _naboj = 100;
        }
    }

    public double getNaboj()
    {
        return _naboj;
    }
}
