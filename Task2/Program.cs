using System;

class Calculator
{
    public void PrintWelcome()
    {
        Console.WriteLine("Welcome to the Calculator");
    }

    public int Add(int num1, int num2)
    {
        return num1 + num2;
    }

    public int Multiply(int num1, int num2 = 1)
    {
        return num1 * num2;
    }
}

class Program
{
    static void Main(string[] args)
    {
        Calculator calc = new Calculator();

        calc.PrintWelcome();

        int sum = calc.Add(10, 20);
        int product1 = calc.Multiply(5, 4); 
        int product2 = calc.Multiply(7); 

        Console.WriteLine("Addition Result: " + sum);
        Console.WriteLine("Multiplication Result (5 * 4): " + product1);
        Console.WriteLine("Multiplication Result (7 * default 1): " + product2);
    }
}