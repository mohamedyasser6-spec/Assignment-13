using System;
using System.Collections.Generic;

namespace Assignment_Advanced_3
{
    // Uses SortedList<int, string> because it automatically keeps entries sorted by key (score)
    // ascending and allows direct index access via Keys[0] and Values[0].
    // For descending order, pass Comparer<int>.Create((a, b) => b.CompareTo(a)) to the constructor.
    public class Leaderboard
    {
        private readonly SortedList<int, string> _scores;

        public Leaderboard()
        {
            _scores = new SortedList<int, string>();
        }

        public void Run()
        {
            Console.WriteLine("--- Exercise 2: Leaderboard ---");

            // 1. Add players by score
            _scores.Add(500, "Ahmed");
            _scores.Add(200, "Sara");
            _scores.Add(800, "Ali");
            _scores.Add(350, "Mona");

            // 2. Print all entries (automatically sorted by score)
            Console.WriteLine("Entries (sorted by score):");
            PrintEntries();

            // 3. Access the first key and first value
            Console.WriteLine($"First Key: {_scores.Keys[0]}, First Value: {_scores.Values[0]}");

            // 4. Check if score 500 exists
            Console.WriteLine($"Does score 500 exist? {_scores.ContainsKey(500)}");

            // 5. Safely get the player with score 999
            if (_scores.TryGetValue(999, out string player999))
            {
                Console.WriteLine($"Player with score 999: {player999}");
            }
            else
            {
                Console.WriteLine("Player with score 999 was not found.");
            }

            // 6. Remove the player with score 200 and print the updated list
            _scores.Remove(200);
            Console.WriteLine("Updated Leaderboard (after removing score 200):");
            PrintEntries();

            Console.WriteLine();
        }

        private void PrintEntries()
        {
            foreach (KeyValuePair<int, string> entry in _scores)
            {
                Console.WriteLine($"{entry.Key} = {entry.Value}");
            }
        }
    }
}
