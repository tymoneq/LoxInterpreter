using System.Net;

namespace LoxInterpreter.App;

public class MyEnvironment
{
    private readonly Dictionary<string, object?> _values = new();
    private readonly MyEnvironment? _Enclosing;

    public MyEnvironment()
    {
        _Enclosing = null;
    }

    public MyEnvironment(MyEnvironment enclosing)
    {
        _Enclosing = enclosing;
    }

    public void Define(string name, object? value)
    {
        _values.Add(name, value);
    }

    public object? Get(Token name)
    {
        if (_values.ContainsKey(name.GetLexeme()))
        {
            return _values[name.GetLexeme()];
        }
        if (_Enclosing != null)
            return _Enclosing.Get(name);

        throw new RuntimeError(name, $"Undefined variable '{name.GetLexeme()}'.");
    }
    public void Assign(Token name, object? value)
    {
        if (_values.ContainsKey(name.GetLexeme()))
        {
            _values[name.GetLexeme()] = value;
            return;
        }
        if (_Enclosing != null)
        {
            _Enclosing.Assign(name, value);
            return;
        }
        throw new RuntimeError(name, $"Undefined variable '{name.GetLexeme()}'.");
    }

    public object? GetAt(int distance, string name) => Ancestor(distance)._values[name];
    public void AssignAt(int distance, Token name, object? value) => Ancestor(distance)._values[name.GetLexeme()] = value;

    private MyEnvironment Ancestor(int distance)
    {
        MyEnvironment environment = this;
        for (int i = 0; i < distance; i++)
        {
            environment = environment._Enclosing!;
        }
        return environment;
    }
}
