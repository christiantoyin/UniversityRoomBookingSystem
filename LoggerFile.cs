using System;
using System.IO;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UniversityRoomBookingSystem
{
    /// <summary>
    /// Ensures only one logger instance exists and writes log entries to the console and a text file.
    /// </summary>
    public class LoggerFile
    {
        private static LoggerFile instance;
        private static string logFile = "Logs.txt";

        private LoggerFile() { }

        public static LoggerFile GetInstance()
        {
            if (instance == null)
                instance = new LoggerFile();
            return instance;
        }

        public void WriteLog(string message)
        {
            string entry = "[LOG " + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + "] " + message;
            Console.WriteLine(entry);
            try
            {
                File.AppendAllText(logFile, entry + "\n");
            }
            catch (Exception ex)
            {
                Console.WriteLine("[Log warning] Failed to write to log file: " + ex.Message);
            }
        }
    }
}


