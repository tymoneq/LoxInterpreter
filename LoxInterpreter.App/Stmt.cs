namespace LoxInterpreter.App;

public abstract record Stmt
{
    public sealed record Expression(Expr ExpressionParam) : Stmt;
    public sealed record Print(Expr ExpressionParam) : Stmt;
    public sealed record Var(Token Name, Expr? Initializer) : Stmt;
    public sealed record Block(List<Stmt?> Statements) : Stmt;
}