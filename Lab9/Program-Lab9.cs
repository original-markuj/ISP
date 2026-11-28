// Вариант 13 Средний Уровень

try
{
    Console.Write("Enter book's name: ");
    string name = Console.ReadLine();

    Console.Write("Enter amount of pages: ");
    int pages = int.Parse(Console.ReadLine());

    Console.Write("Enter book's cost: ");
    double cost = double.Parse(Console.ReadLine());

    Book book = new Book(name,pages,cost);

    book.printStats();
}
catch(Exception e)
{
    Console.WriteLine(e.Message);
}

class Book
{
    private string name;
    private int pages;
    private double cost;
    public Book(string _name, int _pages, double _cost)
    {
        Name = _name;
        Pages = _pages;
        Cost = _cost;
    }

    public string Name
    { 
        private get { return name; }
        set { name = value; }
    }
    public int Pages
    {
        private get { return pages; }
        set { pages = value; }
    }
    public double Cost
    {
        private get { return cost; }
        set
        {
            string[] sName = name.Split(" ");
            if (sName[0] == "Программирование") value *= 2;
            cost = value;
        }
    }
    public double CostPerPage()
    {
        return cost / pages;
    }
    public void printStats()
    {
        Console.WriteLine($" Book's name: {Name}\n Amount of Pages: {Pages}\n Book's Cost: " +
            $"{Cost}\n Cost per Page: {CostPerPage()}");
    }
}