using System;
using System.Collections.Generic;

namespace Assignment_Advanced_3
{
    // Uses Dictionary<string, string> for fast O(1) average key-based lookups
    // mapping unique contact names to phone numbers.
    public class PhoneBook
    {
        private readonly Dictionary<string, string> _contacts;

        public PhoneBook()
        {
            // 1. Create a Dictionary with 4 contacts (name -> phone number)
            _contacts = new Dictionary<string, string>
            {
                { "Ahmed", "01001234567" },
                { "Sara", "01112345678" },
                { "Omar", "01223456789" },
                { "Mona", "01554567890" }
            };
        }

        public void Run()
        {
            Console.WriteLine("--- Exercise 3: Phone Book ---");

            // 2. Add a new contact using [] syntax (adds if missing, updates if present)
            _contacts["Khaled"] = "01099887766";
            Console.WriteLine($"Added Khaled via []: {_contacts["Khaled"]}");

            // 3. Try adding a duplicate using Add(), catch the exception and print the error
            try
            {
                _contacts.Add("Ahmed", "01000000000");
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine($"Add() duplicate error: {ex.Message}");
            }

            // 4. Try adding a duplicate using TryAdd() and print whether it succeeded
            bool tryAddSucceeded = _contacts.TryAdd("Ahmed", "01000000000");
            Console.WriteLine($"TryAdd() duplicate succeeded? {tryAddSucceeded}");

            // 5. Search for a contact that doesn't exist
            string missingContact = "Ziad";
            bool exists = _contacts.ContainsKey(missingContact);
            Console.WriteLine($"Does {missingContact} exist? {exists}");

            // 6. Get a contact with a fallback of "Not Found"
            string lookupResult = _contacts.GetValueOrDefault(missingContact, "Not Found");
            Console.WriteLine($"Lookup {missingContact} with fallback: {lookupResult}");

            // 7. Print all Keys on one line, then all Values on another line
            Console.WriteLine($"Keys: {string.Join(", ", _contacts.Keys)}");
            Console.WriteLine($"Values: {string.Join(", ", _contacts.Values)}");

            Console.WriteLine();
        }
    }
}
