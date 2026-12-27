namespace Assignment_Advanced_3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            StudentGradeManager gradeManager = new StudentGradeManager();
            gradeManager.Run();

            Leaderboard leaderboard = new Leaderboard();
            leaderboard.Run();

            PhoneBook phoneBook = new PhoneBook();
            phoneBook.Run();

            UniqueEmailValidator emailValidator = new UniqueEmailValidator();
            emailValidator.Run();

            PrintQueueSimulator printQueue = new PrintQueueSimulator();
            printQueue.Run();

            BrowserHistory browserHistory = new BrowserHistory();
            browserHistory.Run();
        }
    }
}
