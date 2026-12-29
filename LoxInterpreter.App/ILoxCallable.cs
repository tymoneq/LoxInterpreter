namespace LoxInterpreter.App;

public interface ILoxCallable
{
    public int Arity();
    object? Call(Interpreter interpreter, List<object?> arguments);
}