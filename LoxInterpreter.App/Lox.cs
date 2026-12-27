using System.Runtime.InteropServices;
using System.Text;

namespace LoxInterpreter.App;

public class Lox
{
    private static bool _has_error;

    public static void Main(string[] args)
    {
        if (args.Count() > 1)
        {
            Console.WriteLine("Usage: jlox [script]");
            Environment.Exit(65);
        }
        else if (args.Count() == 1)
        {
            RunFile(args[0]);
        }
        else
        {
            RunPrompt();
        }
    }

    private static void RunFile(string path)
    {

        byte[] bytes = File.ReadAllBytes(Path.GetFullPath(path));
        Run(Encoding.Default.GetString(bytes));
        if (_has_error)
        {
            Environment.Exit(65);
        }
    }
    private static void RunPrompt()
    {
        using StreamReader reader = new StreamReader(Console.OpenStandardInput());

        for (; ; )
        {
            Console.WriteLine("> ");
            string? line = reader.ReadLine();
            if (line == null)
            {
                break;
            }
            Run(line);
            _has_error = false;

        }
    }
    private static void Run(string source)
    {
        Scanner scanner = new Scanner(source);
        List<Token> tokens = scanner.ScanTokens();

        foreach (Token token in tokens)
        {
            Console.WriteLine(token.ToString());
        }
    }

    private static void Error(int line, string message)
    {
        Report(line, "", "message");
    }
    private static void Report(int line, string where, string message)
    {
        Console.Error.WriteLine($"[line {line}] Error {where} : {message}");
        _has_error = true;
    }
}
