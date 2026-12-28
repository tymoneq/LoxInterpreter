namespace LoxInterpreter.App;

public interface ILoxCallable
{
    object Call(Interpreter interpreter, List<object?> arguments);
}