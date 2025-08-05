using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        string[] names = new string[15];
        HashSet<string> uniqueNames = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

        Console.WriteLine("Enter 15 contact names (duplicates allowed):");

        // Input names
        for (int i = 0; i < 15; i++)
        {
            Console.Write("Name " + (i + 1) + ": ");
            names[i] = Console.ReadLine();
            uniqueNames.Add(names[i].Trim()); // Trim spaces and add (case-insensitive)
        }

       
        List<string> sortedNames = new List<string>(uniqueNames);
        sortedNames.Sort(StringComparer.OrdinalIgnoreCase);

        Console.WriteLine("\nDistinct & Sorted Contact List:");
        foreach (string name in sortedNames)
        {
            Console.WriteLine(name);
        }
    }
}

