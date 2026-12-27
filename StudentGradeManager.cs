using System;
using System.Collections.Generic;

namespace Assignment_Advanced_3
{
    // Uses List<int> because it preserves order, allows duplicates, supports index access,
    // and provides Sort, Find, FindAll, RemoveAll, Contains, and ConvertAll.
    public class StudentGradeManager
    {
        private readonly List<int> _grades;

        public StudentGradeManager()
        {
            // 1. Create a collection with the given grades
            _grades = new List<int> { 85, 92, 78, 95, 88, 70, 100, 65 };
        }

        public void Run()
        {
            Console.WriteLine("--- Exercise 1: Student Grade Manager ---");

            // 2. Print the collection, Count, first and last grade
            Console.WriteLine($"Grades: {string.Join(", ", _grades)}");
            Console.WriteLine($"Count: {_grades.Count}");
            Console.WriteLine($"First Grade: {_grades[0]}");
            Console.WriteLine($"Last Grade: {_grades[_grades.Count - 1]}");

            // 3. Sort ascending, then print
            _grades.Sort();
            Console.WriteLine($"Sorted Ascending: {string.Join(", ", _grades)}");

            // 4. Get the first grade above 90
            int firstAbove90 = _grades.Find(g => g > 90);
            Console.WriteLine($"First Grade Above 90: {firstAbove90}");

            // 5. Get all grades below 75 (failing grades)
            List<int> failingGrades = _grades.FindAll(g => g < 75);
            Console.WriteLine($"Failing Grades (< 75): {string.Join(", ", failingGrades)}");

            // 6. Remove all failing grades (below 75)
            int removedCount = _grades.RemoveAll(g => g < 75);
            Console.WriteLine($"Removed {removedCount} failing grade(s).");
            Console.WriteLine($"Remaining Grades: {string.Join(", ", _grades)} (Count: {_grades.Count})");

            // 7. Check if any grade equals 100
            bool hasPerfectScore = _grades.Contains(100);
            Console.WriteLine($"Any grade equals 100? {hasPerfectScore}");

            // 8. Create a List<string> where each grade becomes "Grade: X"
            List<string> formattedGrades = _grades.ConvertAll(g => $"Grade: {g}");
            Console.WriteLine("Formatted Grades:");
            foreach (string entry in formattedGrades)
            {
                Console.WriteLine(entry);
            }

            Console.WriteLine();
        }
    }
}
