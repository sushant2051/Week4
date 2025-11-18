using System;

class Program
{
    static void Main(string[] args)
    {
        Console.Write("Enter marks: ");
        string marksInput = Console.ReadLine();

        Console.Write("Enter total marks: ");
        string totalInput = Console.ReadLine();

        int marks, total;
        if (!int.TryParse(marksInput, out marks) || !int.TryParse(totalInput, out total))
        {
            Console.WriteLine("Invalid input! Please enter integers only.");
            return;
        }
        Console.WriteLine($"before calculation: marks: {marksInput}, total{totalInput}");
        double percentage = (double)marks / total * 100;
        Console.WriteLine($"After calculation: Percentage: {percentage}");

        Console.WriteLine("Percentage: " + percentage + "%");
    }
}