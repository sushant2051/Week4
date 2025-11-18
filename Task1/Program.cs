using System;

class Student
{
    public string name;
    public int age;
    public string address;
    public static string collegeName = "Itahari International College";
}

class Program
{
    static void Main(string[] args)
    {
        Student s1 = new Student();
        s1.name = "Sushant";
        s1.age = 32;
        s1.address = "Birtamode";

        Student s2 = new Student();
        s2.name = "Dhamala";
        s2.age = 24;
        s2.address = "Gauradha";

        Console.WriteLine(" Student 1 ");
        Console.WriteLine("Name: " + s1.name);
        Console.WriteLine("Age: " + s1.age);
        Console.WriteLine("Address: " + s1.address);

        Console.WriteLine("Student 2");
        Console.WriteLine("Name: " + s2.name);
        Console.WriteLine("Age: " + s2.age);
        Console.WriteLine("Address: " + s2.address);

        Console.WriteLine("College Name: " + Student.collegeName);
    }
}