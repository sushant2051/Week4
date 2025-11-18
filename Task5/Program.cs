using System;

enum DayType
{
    Weekday,
    Weekend
}

record Book(string title, string author, double price);

class Program
{
    static void Main(string[] args)
    {
        Console.Write("Enter the day: ");
        string day = Console.ReadLine()?.Trim();

        DayType dayType;

        if (day.Equals("Friday", StringComparison.OrdinalIgnoreCase) ||
            day.Equals("Saturday", StringComparison.OrdinalIgnoreCase))
        {
            dayType = DayType.Weekend;
        }
        else
        {
            dayType = DayType.Weekday;
        }

        Console.WriteLine("It is: " + dayType);

        Book book1 = new Book("C# Programming", "Sushant Goswami", 500);
        Book book2 = book1 with { title = "Advanced C#", price = 750 };

        Console.WriteLine("Book 1:");
        Console.WriteLine(book1);

        var (title, author, price) = book2;
        Console.WriteLine("Book 2 (Deconstructed):");
        Console.WriteLine($"Title: {title}, Author: {author}, Price: {price}");
    }
}