using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        HashSet<string> names = new HashSet<string>();
        HashSet<string> numberid = new HashSet<string>();
        Dictionary<string, int> scores = new Dictionary<string, int>();

        while (true)
        {
            Console.WriteLine();
            Console.WriteLine("======================================");
            Console.WriteLine("TOURNAMENT RANKING MANAGEMENT SYSTEM");
            Console.WriteLine("======================================");
            Console.WriteLine();
            Console.WriteLine("[1] REGISTER PARTICIPANT");
            Console.WriteLine("[2] SEARCH PARTICIPANT");
            Console.WriteLine("[3] DISPLAY ALL PARTICIPANTS");
            Console.WriteLine("[4] DISPLAY TOP SCORER");
            Console.WriteLine("[5] EXIT");
            Console.WriteLine();
            Console.Write("Choose an option: ");
            
            string choice = Console.ReadLine();

            if (choice == "1")
            {
                Console.Write("Enter Participant ID: ");
                string id = Console.ReadLine();
                if (string.IsNullOrEmpty(id))
                {
                    Console.WriteLine("Name cannot be empty.");
                }
                else if (numberid.Contains(id))
                {
                    Console.WriteLine("Participant already registered!");
                }
                else
                {
                    Console.Write("Enter Participant Name: ");
                    string name = Console.ReadLine().Trim();

                    if (string.IsNullOrEmpty(name))
                    {
                        Console.WriteLine("Name cannot be empty.");
                    }
                    else if (names.Contains(name))
                    {
                        Console.WriteLine("Participant already registered!");
                    }
                    else
                    {
                        Console.Write("Enter Score: ");
                        if (int.TryParse(Console.ReadLine(), out int score))
                        {
                            names.Add(name);
                            scores.Add(name, score);
                            Console.WriteLine("\nParticipant successfully registered!");
                        }
                        else
                        {
                            Console.WriteLine("Invalid score. Please enter a number.");
                        }
                    }
                }
            }
            else if (choice == "2")
            {
                Console.Write("Enter Participant ID: ");
                string searchID= Console.ReadLine().Trim();

                if (scores.TryGetValue(searchID, out int score))
                {
                    Console.WriteLine($"Found: {searchID} - Score: {score}");
                }
                else
                {
                    Console.WriteLine("PARTICIPANT NOT FOUND!");
                }
            }
            else if (choice == "3")
            {
                if (scores.Count == 0)
                {
                    Console.WriteLine("No participants registered yet.");
                }
                else
                {
                    Console.WriteLine("REGISTERED PARTICIPANTS: ");
                    foreach (var entry in scores)
                    {
                        Console.WriteLine($"{entry.Key} : {entry.Value}");
                    }
                    Console.WriteLine($"Total Participants: {scores.Count}");
                }
            }
            else if (choice == "4")
            {
                if (scores.Count == 0)
                {
                    Console.WriteLine("No participants available.");
                }
                else
                {
                    int highest = int.MinValue;
                    foreach (var entry in scores)
                    {
                        if (entry.Value > highest)
                        {
                            highest = entry.Value;
                        }
                    }
                    Console.WriteLine("===== TOURNAMENT TOP SCORER =====");
                    foreach (var entry in scores)
                    {
                        if (entry.Value == highest)
                        {
                            Console.WriteLine($"- {entry.Key}");
                        }
                    }
                }
            }
            else if (choice == "5")
            {
                Console.WriteLine("Exiting program.");
                break;
            }
            else
            {
                Console.WriteLine("Invalid choice. Try again.");
            }
        }
    }
}
