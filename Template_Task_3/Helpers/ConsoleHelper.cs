using System;
using System.Collections.Generic;
using System.Text;
using Template_Task_3.Services;

namespace Template_Task_3.Helpers
{
    public class ConsoleHelper
    {
        public static void LogAndDisplay(string message)
        {
            Console.WriteLine(message);
            LogMessages.AddLog(message);
        }
    }
}
