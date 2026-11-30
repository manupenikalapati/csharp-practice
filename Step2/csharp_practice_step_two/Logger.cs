using System;

static class Logger
{
    //feild
    static string logFile = "application1.txt";
    static string logFileDescription = "You have logged in the file in 02-08-2024 at 11:00 AM";

    //property
    static string LogFile { get; set; }

    //constructor

    static Logger()
    {
        Logger.LogFile = "application2.txt";
    }

    static void LogMessage(string level, string message)
    {
        Console.WriteLine($"{DateTime.Now} [{level}] {message}");
    }

    static void LogInfo(string message)
    {
        LogMessage("INFO", message);
    }
    

    static void Main()
    {
        Console.WriteLine($"log file name is: {Logger.logFile}");
        Console.WriteLine(Logger.logFileDescription);
        Console.WriteLine($"log file property name is: {Logger.LogFile}");
        Logger.LogMessage("Basic", Logger.logFileDescription);
        Logger.LogInfo("Application started");
    }

}