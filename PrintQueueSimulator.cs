using System;
using System.Collections.Generic;

namespace Assignment_Advanced_3
{
    // Uses Queue<string> because a printer queue follows FIFO (First-In, First-Out):
    // the first document added is the first one printed.
    public class PrintQueueSimulator
    {
        private readonly Queue<string> _printQueue;

        public PrintQueueSimulator()
        {
            _printQueue = new Queue<string>();
        }

        public void Run()
        {
            Console.WriteLine("--- Exercise 5: Print Queue Simulator ---");

            _printQueue.Enqueue("Report.pdf");
            _printQueue.Enqueue("Invoice.pdf");
            _printQueue.Enqueue("Letter.docx");
            _printQueue.Enqueue("Resume.pdf");
            _printQueue.Enqueue("Photo.jpg");

            // 1. Print queue contents and Count
            Console.WriteLine($"Queue Contents: {string.Join(", ", _printQueue)}");
            Console.WriteLine($"Count: {_printQueue.Count}");

            // 2. Peek next document without removing it
            Console.WriteLine($"Next to print (Peek): {_printQueue.Peek()}");
            Console.WriteLine($"Count after Peek: {_printQueue.Count}");

            // 3. Process the queue using Dequeue
            while (_printQueue.Count > 0)
            {
                string doc = _printQueue.Dequeue();
                Console.WriteLine($"Printing: {doc}");
            }

            // 4. Try TryDequeue on the now-empty queue
            bool dequeued = _printQueue.TryDequeue(out string emptyDoc);
            Console.WriteLine($"TryDequeue on empty queue succeeded? {dequeued}");
            Console.WriteLine($"Returned value: {(emptyDoc == null ? "null" : emptyDoc)} (no exception thrown, unlike Dequeue()).");

            Console.WriteLine();
        }
    }
}
