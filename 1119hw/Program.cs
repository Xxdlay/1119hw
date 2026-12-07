using System;
using System.Collections.Generic;

namespace Homework
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Task 1
            Console.WriteLine("=== Task 1 ===");
            Console.Write("Enter file path: ");
            string filePath = Console.ReadLine();

            Console.WriteLine("Choose filter pattern:");
            Console.WriteLine("1 - Sentences with at least one lowercase English letter");
            Console.WriteLine("2 - Sentences with at least one digit");
            Console.WriteLine("3 - Sentences with at least one uppercase English letter");
            Console.Write("Your choice: ");
            string choice = Console.ReadLine();

            SentenceSearcher.Search(filePath, choice);

            Console.WriteLine("==========");

            // Task 2
            Console.WriteLine("=== Task 2 ===");
            FakeUserGenerator generator = new FakeUserGenerator();
            List<FakeUser> users = generator.GenerateUsers(5);

            Console.WriteLine($"Generated {users.Count} fake users:");
            for (int i = 0; i < users.Count; i++)
            {
                Console.WriteLine($"--- User #{i + 1} ---");
                Console.WriteLine(users[i]);
            }
        }
    }
}