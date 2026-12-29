namespace LoxInterpreter.App;

public class LoxInstance
{
    private readonly LoxClass _Class;
    private readonly Dictionary<string, object?> _Fields = new();

    public LoxInstance(LoxClass klass)
    {
        _Class = klass;
    }
    public object? Get(Token name)
    {
        if (_Fields.ContainsKey(name.GetLexeme()))
        {
            return _Fields[name.GetLexeme()];
        }
        LoxFunction? method = _Class.FindMethod(name.GetLexeme());
        if (method != null)
        {
            return method.Bind(this);
        }

        throw new RuntimeError(name, $"Undefined property '{name.GetLexeme()}'.");
    }

    public void Set(Token name, object? value)
    {
        if (_Fields.ContainsKey(name.GetLexeme()))
        {
            _Fields[name.GetLexeme()] = value;
            return;
        }
        throw new RuntimeError(name, $"Undefined property '{name.GetLexeme()}'.");
    }

    public override string ToString()
    {
        return $"{_Class.Name} instance";
    }
}