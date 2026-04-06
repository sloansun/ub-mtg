using System;
using System.Collections.Generic;

public class PlayerRandomAssignment
{
    //arrays for possibilities

    List<string> colors = new List<string> { "Red", "White", "Blue", "Black", "Green" };
    List<string> builds = new List<string> { "Creatures", "Spells", "Artifacts/Enchantments" };

    //methods
    public void DeckParamAssignment(int numOfPlayers)
    {
        numOfPlayers = 12;

        List<List<string>> players = new List<List<string>>();
        Random rand = new Random();

        for (int i = 0; i < numOfPlayers; i++)
        {
            List<string> player = new List<string>();

            string primaryColor = colors[rand.Next(colors.Count)];
            string secondaryColor = colors[rand.Next(colors.Count)];
            string randomBuild = builds[rand.Next(builds.Count)];

            player.Add(primaryColor);
            player.Add(secondaryColor);
            player.Add(randomBuild);

            players.Add(player);

        }

        for (int i = 0; i < players.Count; i++)
        {
            Console.WriteLine($"Player {i + 1}: Primary Color = {players[i][0]}, Secondary Color = {players[i][1]}, Build Focus = {players[i][2]}");
        }
    }
}

class Program
{
    static void Main(string[] args)
    {
        PlayerRandomAssignment assignment = new PlayerRandomAssignment();
        assignment.DeckParamAssignment(12);

        Console.ReadLine();
    }
}