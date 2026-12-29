namespace LoxInterpreter.App;

public abstract record Expr
{
    public sealed record Binary(Expr Left, Token Op, Expr Right) : Expr;
    public sealed record Grouping(Expr Expression) : Expr;
    public sealed record Literal(object? Value) : Expr;
    public sealed record Unary(Token Op, Expr Right) : Expr;
    public sealed record Variable(Token Name) : Expr;
    public sealed record Assign(Token Name, Expr Value) : Expr;
    public sealed record Logical(Expr Left, Token Op, Expr Right) : Expr;
    public sealed record Call(Expr Callee, Token Paren, List<Expr> Arguments) : Expr;
    public sealed record Get(Expr Object, Token Name) : Expr;
    public sealed record Set(Expr Object, Token Name, Expr Value) : Expr;
    public sealed record This(Token Keyword) : Expr;
    public sealed record Super(Token keyword, Token Method) : Expr;
}