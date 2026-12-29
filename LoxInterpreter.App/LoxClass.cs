namespace LoxInterpreter.App;

public class LoxClass : ILoxCallable
{
    public string Name { get; }

    public LoxClass(string name)
    {
        Name = name;
    }

    public object? Call(Interpreter interpreter, List<object?> arguments)
    {
        LoxInstance instance = new LoxInstance(this);
        return instance;
    }
    public int Arity()
    {
        return 0;
    }


    public override string ToString()
    {
        return Name;
    }
}