namespace LoxInterpreter.App;

public abstract record Stmt
{
    public sealed record Expression(Expr ExpressionParam) : Stmt;
    public sealed record Print(Expr ExpressionParam) : Stmt;
    public sealed record If(Expr Condition, Stmt ThenBranch, Stmt? ElseBranch) : Stmt;
    public sealed record Var(Token Name, Expr? Initializer) : Stmt;
    public sealed record Block(List<Stmt?> Statements) : Stmt;
    public sealed record While(Expr Condition, Stmt Body) : Stmt;
    public sealed record Function(Token Name, List<Token> Params, List<Stmt?> Body) : Stmt;
    public sealed record Return(Token Keyword, Expr? Value) : Stmt;
    public sealed record Class(Token Name, Expr.Variable? SuperClass, List<Function> Methods) : Stmt;
}