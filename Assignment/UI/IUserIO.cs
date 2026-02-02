using System;
using System.Collections.Generic;
using System.Text;

namespace Assignment.UI
{
    public interface IUserIO
    {
        string ReadString(string prompt);
        int ReadInt(string prompt);
        double ReadDouble(string prompt);
        void WriteLine(string message);
    }
}
