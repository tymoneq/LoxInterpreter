using System.Runtime.InteropServices;

namespace LoxInterpreter.App;

public class LoxFunction : ILoxCallable
{
    private readonly Stmt.Function _declaration;
    private readonly MyEnvironment _closure;
    private readonly bool IsInitializer;
    public LoxFunction(Stmt.Function declaration, MyEnvironment closure, bool isInitializer)
    {
        _declaration = declaration;
        _closure = closure;
        IsInitializer = isInitializer;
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
            if (IsInitializer)
            {
                return _closure.GetAt(0, "this");
            }
            return returnValue.Value;
        }

        if (IsInitializer)
        {
            return _closure.GetAt(0, "this");
        }

        return null;
    }
    public int Arity()
    {
        return _declaration.Params.Count;
    }
    public LoxFunction Bind(LoxInstance instance)
    {
        MyEnvironment environment = new MyEnvironment(_closure);
        environment.Define("this", instance);
        return new LoxFunction(_declaration, environment, IsInitializer);
    }

    public override string ToString()
    {
        return $"<fn {_declaration.Name.GetLexeme()}>";
    }

}