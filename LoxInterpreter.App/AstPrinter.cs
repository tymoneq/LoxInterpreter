using System.ComponentModel;
using System.Globalization;
using System.Text;
namespace LoxInterpreter.App;

public static class AstPrinter
{
    public static string Print(Expr expr) => expr switch
    {
        Expr.Binary(var left, var op, var right) => Parenthesize(op.GetLexeme(), left, right),
        Expr.Grouping(var inner) => Parenthesize("group", inner),
        Expr.Unary(var op, var right) => Parenthesize(op.GetLexeme(), right),
        Expr.Literal(null) => "nil",
        Expr.Literal(var value) => Convert.ToString(value, CultureInfo.InvariantCulture) ?? "",
        _ => throw new InvalidOperationException("Unknown operation")
    };

    private static string Parenthesize(string name, params Expr[] exprs)
    {
        var builder = new StringBuilder();
        builder.Append('(').Append(name);
        foreach (Expr expr in exprs)
        {
            builder.Append(' ');
            builder.Append(Print(expr));
        }
        builder.Append(')');
        return builder.ToString();
    }
}