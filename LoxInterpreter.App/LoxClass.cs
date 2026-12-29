namespace LoxInterpreter.App;

public class LoxClass : ILoxCallable
{
    public string Name { get; }
    private readonly Dictionary<string, LoxFunction> _Methods;
    private readonly LoxClass? _SuperClass;

    public LoxClass(string name, LoxClass? superClass, Dictionary<string, LoxFunction> methods)
    {
        Name = name;
        _Methods = methods;
        _SuperClass = superClass;
    }

    public object? Call(Interpreter interpreter, List<object?> arguments)
    {
        LoxInstance instance = new LoxInstance(this);
        LoxFunction? initializer = FindMethod("init");
        if (initializer != null)
        {
            initializer.Bind(instance).Call(interpreter, arguments);
        }
        return instance;
    }
    public int Arity()
    {
        LoxFunction? initializer = FindMethod("init");
        if (initializer == null)
            return 0;
        return initializer.Arity();
    }

    public LoxFunction? FindMethod(string name)
    {
        if (_Methods.TryGetValue(name, out LoxFunction? method))
        {
            return method;
        }
        if (_SuperClass != null)
        {
            return _SuperClass.FindMethod(name);
        }
        return null;
    }

    public override string ToString()
    {
        return Name;
    }
}