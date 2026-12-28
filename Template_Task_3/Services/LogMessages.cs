using System;
using System.Collections.Generic;
using System.Text;

namespace Template_Task_3.Services
{
    public class LogMessages
    {
        // List: enkel logg över vad som hänt i programmet — ordnad och växer dynamiskt
        static List<string> logMessages = new List<string>();


        public static void AddLog(string message)
        {
            logMessages.Add($"{DateTime.Now:yyyy-MM-dd HH:mm:ss}: {message}");
        }

        public static void PrintLog()
        {
            Console.WriteLine("=== Händelselogg ===");

            if (logMessages.Count == 0)
                Console.WriteLine("Inga loggmeddelanden finns.");
            else
            {
                foreach (string message in logMessages)
                {
                    Console.WriteLine(message);
                }
            }
        }

        public static void SaveLogToFile()
        {
            if (logMessages.Count == 0)
            {
                Console.WriteLine("Det finns inga loggmeddelanden att spara.");
            }
            else
            {
                File.WriteAllLines("logg.txt", logMessages);
                string filePath = Path.GetFullPath("logg.txt");

                Console.WriteLine($"Sparade {logMessages.Count} rader till \"logg.txt\".\nFilen finns här: {filePath}");
            }
        }
    }
}
