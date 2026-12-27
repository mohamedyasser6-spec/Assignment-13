using System;
using System.Collections.Generic;

namespace Assignment_Advanced_3
{
    // Uses Stack<string> because browser Back navigation follows LIFO (Last-In, First-Out):
    // the most recently visited page is the first one left when pressing Back.
    public class BrowserHistory
    {
        private readonly Stack<string> _history;

        public BrowserHistory()
        {
            _history = new Stack<string>();
        }

        public void Run()
        {
            Console.WriteLine("--- Exercise 6: Browser History (Undo) ---");

            // 1. Push 5 URLs
            _history.Push("google.com");
            _history.Push("github.com");
            _history.Push("stackoverflow.com");
            _history.Push("youtube.com");
            _history.Push("claude.ai");

            // 2. Peek to see the current page (top of stack)
            Console.WriteLine($"Current Page (Peek): {_history.Peek()}");

            // 3. Press "back" 3 times using Pop
            for (int i = 1; i <= 3; i++)
            {
                string leftPage = _history.Pop();
                Console.WriteLine($"Back #{i} - Left: {leftPage}");
            }

            // 4. Print the current page after going back
            Console.WriteLine($"Current Page after going back: {_history.Peek()}");

            // Clear remaining pages so we can test TryPop on an empty stack
            _history.Clear();

            // 5. Try TryPop on an empty stack
            bool popped = _history.TryPop(out string emptyPage);
            Console.WriteLine($"TryPop on empty stack succeeded? {popped}");
            Console.WriteLine($"Returned value: {(emptyPage == null ? "null" : emptyPage)} (no exception thrown, unlike Pop()).");
        }
    }
}
