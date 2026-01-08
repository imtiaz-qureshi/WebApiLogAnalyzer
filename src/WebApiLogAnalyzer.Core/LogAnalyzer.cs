using System;
using System.Globalization;
using System.Text.Json;
using System.Text.RegularExpressions;



namespace WebApiLogAnalyzer.Core;
public class NginxLogEntry
{
    public string IP { get; set; }
    public string User { get; set; }
    public DateTime Timestamp { get; set; }
    public string Method { get; set; }
    public string Url  { get; set; }
    public string Protocol { get; set; }
    public int Status { get; set; }
    public string Referrer { get; set; }
    public string UserAgent { get; set; }
}
public class NginxLogParser
{
    private static readonly Regex nginxLogReges = new  Regex(
        @"^(?<ip>\S+) - (?<user>\S+) \[(?<timestamp>[^\]]+)\] ""(?<method>\S+) (?<url>\S+) (?<protocol>[^""]+)"" (?<status>\d{3}) (?<size>\d+) ""(?<referer>[^""]*)"" ""(?<useragent>[^""]*)""$",
        RegexOptions.Compiled | RegexOptions.IgnoreCase
    );

    public static NginxLogEntry ParseLogEntry(string LogEntryLine)
    {
      var match = nginxLogReges.Match(LogEntryLine);
      if (!match.Success)
      {
        throw new ArgumentException("Invalid log entry format");
      }
      return new NginxLogEntry
      {
         IP = match.Groups["ip"].Value,
         User = match.Groups["user"].Value,
         Timestamp = ParseNginxTimestamp(match.Groups["timestamp"].Value),
         Method = match.Groups["method"].Value,
         Url = match.Groups["url"].Value,
         Protocol = match.Groups["protocol"].Value,
         Status = int.Parse(match.Groups["status"].Value),
         Referrer = match.Groups["referer"].Value,
         UserAgent = match.Groups["useragent"].Value
      };
    }
    private static DateTime ParseNginxTimestamp(string timestamp)
    {
        string[] formats =
        {
            "dd/MM/yyyy:HH:mm:ss zzz",
            "dd/MMM/yyyy:HH:mm:ss K",
            "dd/MMM/yyyy:HH:mm:ss",
        };

        if(DateTime.TryParseExact(timestamp, formats, 
        CultureInfo.InvariantCulture,
        DateTimeStyles.None, out var dt))
        {
            return dt;
        }
        
        return DateTime.MinValue;
    }
}

public class LogAnalyzer
{
    public string AnalyzeLogs(string logContent)
    {
        // Basic implementation placeholder

        return "Log analysis complete";
    }
    public Dictionary<string, string> ParseLog(string logContent)
    {
        // Parse log 
        Dictionary<string, string> parsedLogJson = new Dictionary<string, string>();
        Console.WriteLine("Parsing Log");
        Console.WriteLine(logContent);

        return parsedLogJson;
    }
    public Dictionary<string, string> ParseLogLine(string logLine)
    {
        // Parse log line
        Dictionary<string, string> parsedLogLineJson = new Dictionary<string, string>();
        Console.WriteLine("Parsing Log Line");
        Console.WriteLine(logLine);

        return parsedLogLineJson;
    }

}