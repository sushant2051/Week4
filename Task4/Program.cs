using System;

class Player
{
    public string playerName;
    public int level;
    public int health;

    public Player()
    {
        Console.WriteLine("Default constructor has been called");
    }
    public Player(string name, int lvl, int hp)
    {
        playerName = name;
        level = lvl;
        health = hp;
    }
}

class Program
{
    static void Main(string[] args)
    {
        Player p1 = new Player();
        p1.playerName = "Unknown";
        p1.level = 0;
        p1.health = 0;

        Player p2 = new Player("Sushant", 7, 98);

        Console.WriteLine("Player 1");
        Console.WriteLine("Name: " + p1.playerName);
        Console.WriteLine("Level: " + p1.level);
        Console.WriteLine("Health: " + p1.health);

        Console.WriteLine(" Player 2");
        Console.WriteLine("Name: " + p2.playerName);
        Console.WriteLine("Level: " + p2.level);
        Console.WriteLine("Health: " + p2.health);
    }
}