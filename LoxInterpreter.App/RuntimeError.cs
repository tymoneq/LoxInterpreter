namespace LoxInterpreter.App;


public class RuntimeError(Token token, string message) : Exception(message)
{
    public Token Token { get; } = token;
}
public class ParseError : Exception { };