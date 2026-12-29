namespace LoxInterpreter.App;

public class LoxFunction : ILoxCallable
{
    private readonly Stmt.Function _declaration;
    private readonly MyEnvironment _closure;
    public LoxFunction(Stmt.Function declaration, MyEnvironment closure)
    {
        _declaration = declaration;
        _closure = closure;
    }

    public object? Call(Interpreter interpreter, List<object?> arguments)
    {
        MyEnvironment environment = new MyEnvironment(_closure);
        for (int i = 0; i < _declaration.Params.Count; i++)
        {
            environment.Define(_declaration.Params[i].GetLexeme(), arguments[i]);
        }
        try
        {
            interpreter.ExecuteBlock(_declaration.Body, environment);
        }
        catch (Return returnValue)
        {
            return returnValue.Value;
        }
        return null;
    }
    public int Arity()
    {
        return _declaration.Params.Count;
    }

    public override string ToString()
    {
        return $"<fn {_declaration.Name.GetLexeme()}>";
    }

}