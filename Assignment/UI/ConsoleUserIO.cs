using Assignment;

namespace Assignment.UI
{
    public class ConsoleUserIO : IUserIO
    {
        public string ReadString(string prompt) => ConsoleReader.ReadString(prompt);
        public int ReadInt(string prompt) => ConsoleReader.ReadInteger(prompt);
        public double ReadDouble(string prompt) => ConsoleReader.ReadDouble(prompt);

        public void WriteLine(string message)
        {
            System.Console.WriteLine(message);
        }
    }
}
