using System.Data;
using System.Globalization;

namespace LoxInterpreter.App;

public class Interpreter
{

    public void Interpret(List<Stmt> statements)
    {
        try
        {
            foreach (Stmt statement in statements)
            {
                Execute(statement);
            }
        }
        catch (RuntimeError error)
        {
            Lox.ReportRuntimeError(error);
        }
    }
    private static void Execute(Stmt statement)
    {
        switch (statement)
        {
            case Stmt.Expression(var expr):
                Evaluate(expr);
                break;

            case Stmt.Print(var expr):
                Console.WriteLine(Stringify(Evaluate(expr)));
                break;
            default:
                throw new InvalidOperationException("Unknown instruction");
        }
    }

    private static object? Evaluate(Expr expr) => expr switch
    {
        Expr.Literal(var value) => value,
        Expr.Grouping(var inner) => Evaluate(inner),
        Expr.Unary(var op, var right) => EvaluateUnary(op, Evaluate(right)),
        Expr.Binary(var left, var op, var right) => EvaluateBinary(Evaluate(left), op, Evaluate(right)),
        _ => throw new InvalidOperationException("Unknown expression")
    };

    private static object? EvaluateUnary(Token op, object? right) => (op.GetTokenType(), right) switch
    {
        (TokenType.MINUS, double n) => -n,
        (TokenType.MINUS, _) => throw new RuntimeError(op, "Operand must be a number"),
        (TokenType.BANG, _) => !IsTruthy(right),
        _ => throw new RuntimeError(op, "Unknown unary operand")
    };

    private static object? EvaluateBinary(object? left, Token op, object? right) => (op.GetTokenType(), left, right) switch
    {

        (TokenType.EQUAL_EQUAL, _, _) => Equals(left, right),
        (TokenType.BANG_EQUAL, _, _) => !Equals(left, right),

        (TokenType.PLUS, double a, double b) => a + b,
        (TokenType.PLUS, string a, string b) => a + b,
        (TokenType.PLUS, _, _) =>
            throw new RuntimeError(op, "Operands must be two numbers or two strings."),

        (TokenType.MINUS, double a, double b) => a - b,
        (TokenType.STAR, double a, double b) => a * b,
        (TokenType.SLASH, double a, double b) => a / b,

        (TokenType.GREATER, double a, double b) => a > b,
        (TokenType.GREATER_EQUAL, double a, double b) => a >= b,
        (TokenType.LESS, double a, double b) => a < b,
        (TokenType.LESS_EQUAL, double a, double b) => a <= b,

        _ => throw new RuntimeError(op, "Operands must be numbers.")
    };

    private static bool IsTruthy(object? value) => value switch
    {
        null => false,
        bool b => b,
        _ => true
    };

    private static string Stringify(object? value) => value switch
    {
        null => "nil",
        bool b => b ? "true" : "false",
        double d => d.ToString(CultureInfo.InvariantCulture),
        _ => value.ToString() ?? ""
    };

}