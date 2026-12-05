// Вариант 13 Базовый Уровень

using System.Runtime.InteropServices.Marshalling;

try
{
    Console.Write("Enter organisation's name: ");
    string organisation = Console.ReadLine();

    Console.Write("Enter amount of working stations: ");
    int wStations = int.Parse(Console.ReadLine());

    Console.Write("Enter average distance between stations: ");
    double distance = double.Parse(Console.ReadLine());

    Computers computers = new Computers(organisation, wStations, distance);
    Console.WriteLine(computers.ToString());

    Console.WriteLine();

    Console.Write("Enter organisation's name: ");
    organisation = Console.ReadLine();

    Console.Write("Enter amount of working stations: ");
    wStations = int.Parse(Console.ReadLine());

    Console.Write("Enter average distance between stations: ");
    distance = double.Parse(Console.ReadLine());

    Console.Write("Enter average ethernet speed: ");
    double eSpeed = double.Parse(Console.ReadLine());

    AddComputer addcomputer = new AddComputer(organisation, wStations, distance, eSpeed);
    Console.WriteLine(addcomputer.ToString());

}
catch (Exception e)
{
    Console.WriteLine(e.Message);
}

class Computers
{
    private string name;
    private int wStations;
    private double distance;
    public Computers(string _name, int _wStations, double _distance)
    {
        name = _name;
        wStations = _wStations;
        distance = _distance;
    }
    public virtual double Q()
    {
        return wStations * distance;
    }
    public override string? ToString()
    {
        return $"Name: {name}, Working Stations: {wStations}, Average Distance between: {distance}," +
            $"Q: {Q()}";
    }
}

class AddComputer : Computers
{
    private string name;
    private int wStations;
    private double distance;
    private double eSpeed;
    public AddComputer(string _name, int _wStations, double _distance, double _eSpeed) : base(_name,_wStations,_distance)
    {
        name = _name;
        wStations = _wStations;
        distance = _distance;
        eSpeed = _eSpeed;
    }
    public override double Q()
    {
        return wStations * distance;
    }
    public double P()
    {
        return Q() * eSpeed;
    }
    public override string? ToString()
    {
        return $"Name: {name}, Working Stations: {wStations}, Average Distance between: {distance}," +
            $"Q: {Q()}, P: {P()}";
    }
}