using System;
using System.Collections.Generic;

namespace Assignment_Advanced_3
{
    // Uses HashSet<string> with StringComparer.OrdinalIgnoreCase to store unique emails
    // ignoring letter casing, and HashSet<int> for set operations.
    public class UniqueEmailValidator
    {
        private readonly HashSet<string> _emails;

        public UniqueEmailValidator()
        {
            // 1. Create a HashSet<string> with a case-insensitive comparer
            _emails = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        }

        public void Run()
        {
            Console.WriteLine("--- Exercise 4: Unique Email Validator ---");

            // 2. Add the 4 emails
            _emails.Add("ahmed@test.com");
            _emails.Add("AHMED@test.com");
            _emails.Add("sara@test.com");
            _emails.Add("Sara@Test.Com");

            // 3. Print Count and explain why
            Console.WriteLine($"Stored Emails Count: {_emails.Count}");
            Console.WriteLine($"Stored Emails: {string.Join(", ", _emails)}");
            Console.WriteLine("Why: HashSet stores only unique items, and OrdinalIgnoreCase ignores letter casing, so duplicate emails differing only by case were ignored.");

            // 4. Create Set A and Set B
            HashSet<int> setA = new HashSet<int> { 1, 2, 3, 4, 5 };
            HashSet<int> setB = new HashSet<int> { 4, 5, 6, 7, 8 };

            // 5. Copy setA before each operation because UnionWith, IntersectWith, and ExceptWith modify the set in place
            HashSet<int> unionResult = new HashSet<int>(setA);
            unionResult.UnionWith(setB);
            Console.WriteLine($"UnionWith: {string.Join(", ", unionResult)}");

            HashSet<int> intersectResult = new HashSet<int>(setA);
            intersectResult.IntersectWith(setB);
            Console.WriteLine($"IntersectWith: {string.Join(", ", intersectResult)}");

            HashSet<int> exceptResult = new HashSet<int>(setA);
            exceptResult.ExceptWith(setB);
            Console.WriteLine($"ExceptWith (A - B): {string.Join(", ", exceptResult)}");

            // 6. Check if {1, 2} is a subset of Set A
            HashSet<int> subSet = new HashSet<int> { 1, 2 };
            Console.WriteLine($"Is {{1, 2}} a subset of Set A? {subSet.IsSubsetOf(setA)}");

            Console.WriteLine();
        }
    }
}
