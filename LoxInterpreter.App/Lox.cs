using System.Text;

namespace LoxInterpreter.App;

public class Lox
{
    private static bool _has_error;
    private static Interpreter _interpreter = new Interpreter();

    public static void Main(string[] args)
    {
        if (args.Length > 1)
        {
            Console.WriteLine("Usage: jlox [script]");
            Environment.Exit(65);
        }
        else if (args.Length == 1)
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

        Parser parser = new Parser(tokens);
        List<Stmt?> statements = parser.Parse();

        // Stop if parser error
        if (_has_error) return;

        Resolver resolver = new Resolver(_interpreter);
        resolver.Resolve(statements);

        // stop if resolver error
        if (_has_error) return;

        _interpreter.Interpret(statements);
    }

    public static void Error(int line, string message)
    {
        Report(line, "", message);
    }
    public static void Error(Token token, string message)
    {
        if (token.GetTokenType() == TokenType.EOF)
        {
            Report(token.GetLine(), " at end", message);
        }
        else
        {
            Report(token.GetLine(), " at '" + token.GetLexeme() + "'", message);
        }
    }
    private static void Report(int line, string where, string message)
    {
        Console.Error.WriteLine($"[line {line}] Error {where} : {message}");
        _has_error = true;
    }
    public static void ReportRuntimeError(RuntimeError error)
    {
        Console.Error.WriteLine($"Error {error}");
        _has_error = true;
    }
}
