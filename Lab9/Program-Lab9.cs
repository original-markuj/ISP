// Вариант 13 Средний Уровень (Лаба 9 + 10)

try
{
    Console.Write("Enter book's name: ");
    string name = Console.ReadLine();

    Console.Write("Enter amount of pages: ");
    int pages = int.Parse(Console.ReadLine());

    Console.Write("Enter book's cost: ");
    double cost = double.Parse(Console.ReadLine());

    Console.Write("Enter book's discount (leave 0 for lab 9): ");
    int discount = int.Parse(Console.ReadLine());

    if (discount == 0)
    {
        Book book = new Book(name, pages, cost);

        Console.WriteLine(book.ToString());
    }
    else
    {
        Library library = new Library(name, pages, cost, discount);

        library.PrintAll();
    }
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
    public override string? ToString()
    {
        return $" Book's name: {Name}\n Amount of Pages: {Pages}\n Book's Cost: " +
            $"{Cost}\n Cost per Page: {CostPerPage()}";
    }
}

class Library: Book
{
    private string name;
    private int pages;
    private double cost;
    private int discount;
    public Library(string _name, int _pages, double _cost, int _discount)
        : base( _name, _pages, _cost )
    {
        Name = _name;
        Pages = _pages;
        Cost = _cost;
        discount = _discount;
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
    private double CostWithDiscount()
    {
        return cost - (cost * discount / 100);
    }
    public void PrintAll()
    {
        base.ToString();
        Console.WriteLine($" Cost with discount: {CostWithDiscount()}");
    }
}
