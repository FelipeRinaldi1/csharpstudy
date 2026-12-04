Console.Clear();

string logFile = "logs.txt";
string timestamp = DateTime.Now.ToString("hh:mm:ss");

File.AppendAllText(logFile, $"[{timestamp}] First Log {Environment.NewLine}");
File.AppendAllText(logFile, $"[{timestamp}] Second Log {Environment.NewLine}");

Console.WriteLine("Event Logged");

//reading logs

using StreamReader reader = new StreamReader(logFile);
string line;

while ((line = reader.ReadLine()) != null)
{
    Console.WriteLine(line);
}

//counting all logs

string[] allLines = File.ReadAllLines(logFile);
Console.WriteLine($"\nTotal Events Logged: {allLines.Length}");

if (allLines.Length > 10)
{
    File.WriteAllText(logFile, "");
    Console.WriteLine("Cleaning archive...");
}