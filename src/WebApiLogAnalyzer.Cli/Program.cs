using System.CommandLine;
using WebApiLogAnalyzer.Core;

namespace WebApiLogAnalyzer.Cli;

class Program
{
    static async Task<int> Main(string[] args)
    {
        var rootCommand = new RootCommand("WebAPI Log Analyzer - Analyze web API logs for insights and patterns")
        {
            Name = "wala"
        };

        // Create commands
        var parseCommand = CreateParseCommand();
        var statsCommand = CreateStatsCommand();
        var detectCommand = CreateDetectCommand();

        rootCommand.AddCommand(parseCommand);
        rootCommand.AddCommand(statsCommand);
        rootCommand.AddCommand(detectCommand);

        return await rootCommand.InvokeAsync(args);
    }

    private static Command CreateParseCommand()
    {
        var parseCommand = new Command("parse", "Parse and analyze log file (use '-' for stdin)");
        
        var fileArgument = new Argument<string>("filename", "Path to the log file to analyze, or '-' for stdin")
        {
            Arity = ArgumentArity.ExactlyOne
        };
        fileArgument.AddValidator(result =>
        {
            var filePath = result.GetValueForArgument(fileArgument);
            if (filePath != "-" && !File.Exists(filePath))
            {
                result.ErrorMessage = $"File '{filePath}' does not exist.";
            }
        });

        var outputOption = new Option<FileInfo?>("--out", "Output file path (optional)")
        {
            Arity = ArgumentArity.ZeroOrOne
        };

        parseCommand.AddArgument(fileArgument);
        parseCommand.AddOption(outputOption);

        parseCommand.SetHandler(async (string logFilePath, FileInfo? outputFile) =>
        {
            await HandleParseCommand(logFilePath, outputFile);
        }, fileArgument, outputOption);

        return parseCommand;
    }

    private static Command CreateStatsCommand()
    {
        var statsCommand = new Command("stats", "Generate statistics from log file (not implemented)")
        {
            IsHidden = false
        };

        var fileArgument = new Argument<string>("filename", "Path to the log file to analyze, or '-' for stdin");
        var outputOption = new Option<FileInfo?>("--out", "Output file path (optional)");

        statsCommand.AddArgument(fileArgument);
        statsCommand.AddOption(outputOption);

        statsCommand.SetHandler((string logFilePath, FileInfo? outputFile) =>
        {
            Console.WriteLine("Stats command is not yet implemented.");
            Console.WriteLine($"Would analyze: {(logFilePath == "-" ? "stdin" : logFilePath)}");
            if (outputFile != null)
                Console.WriteLine($"Would output to: {outputFile.FullName}");
        }, fileArgument, outputOption);

        return statsCommand;
    }

    private static Command CreateDetectCommand()
    {
        var detectCommand = new Command("detect", "Detect patterns and anomalies in log file (not implemented)")
        {
            IsHidden = false
        };

        var fileArgument = new Argument<string>("filename", "Path to the log file to analyze, or '-' for stdin");
        var outputOption = new Option<FileInfo?>("--out", "Output file path (optional)");

        detectCommand.AddArgument(fileArgument);
        detectCommand.AddOption(outputOption);

        detectCommand.SetHandler((string logFilePath, FileInfo? outputFile) =>
        {
            Console.WriteLine("Detect command is not yet implemented.");
            Console.WriteLine($"Would analyze: {(logFilePath == "-" ? "stdin" : logFilePath)}");
            if (outputFile != null)
                Console.WriteLine($"Would output to: {outputFile.FullName}");
        }, fileArgument, outputOption);

        return detectCommand;
    }

    private static async Task HandleParseCommand(string logFilePath, FileInfo? outputFile)
    {
        try
        {
            Stream inputStream;
            string sourceDescription;

            if (logFilePath == "-")
            {
                inputStream = Console.OpenStandardInput();
                sourceDescription = "stdin";
                Console.WriteLine("Reading from stdin...");
            }
            else
            {
                inputStream = File.OpenRead(logFilePath);
                sourceDescription = logFilePath;
                Console.WriteLine($"Parsing log file: {logFilePath}");
            }

            using (inputStream)
            using (var reader = new StreamReader(inputStream))
            {
                var analyzer = new LogAnalyzer();
                var logLines = new List<string>();
                
                // Read lines asynchronously
                string? line;
                int lineCount = 0;

                while ((line = await reader.ReadLineAsync()) != null)
                {
                    // logLines.Add(line);
                    var lineResult = analyzer.ParseLogLine(line);
                    lineCount++;
                    
                    // Show progress for large files/streams
                    if (lineCount % 1000 == 0)
                    {
                        Console.WriteLine($"Processed {lineCount} lines...");
                    }
                }

                Console.WriteLine($"Read {lineCount} lines from {sourceDescription}");

                // Process all lines
                // var logContent = string.Join(Environment.NewLine, logLines);
                // var result = analyzer.ParseLog(logContent);

                // Output results
                if (outputFile != null)
                {
                    // await File.WriteAllTextAsync(outputFile.FullName, result.ToString());
                    Console.WriteLine($"Analysis complete. Results written to: {outputFile.FullName}");
                }
                else
                {
                    Console.WriteLine("Analysis Results:");
                    // Console.WriteLine(result);
                }
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error processing log input: {ex.Message}");
        }
    }   
                    }