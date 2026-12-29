using System.Data;
using System.Globalization;

namespace LoxInterpreter.App;

public class Interpreter
{

    public MyEnvironment Globals { get; } = new();
    private MyEnvironment _environment;
    private readonly Dictionary<Expr, int> _locals = new Dictionary<Expr, int>(ReferenceEqualityComparer.Instance);
    public void Resolve(Expr expr, int depth) => _locals[expr] = depth;

    public Interpreter()
    {
        _environment = Globals;
        Globals.Define("clock", new Clock());
    }
    public void Interpret(List<Stmt?> statements)
    {
        try
        {
            foreach (Stmt? statement in statements)
            {
                if (statement == null)
                    continue;
                Execute(statement);
            }
        }
        catch (RuntimeError error)
        {
            Lox.ReportRuntimeError(error);
        }
    }
    private void Execute(Stmt statement)
    {
        switch (statement)
        {
            case Stmt.Expression(var expr):
                Evaluate(expr);
                break;

            case Stmt.Print(var expr):
                Console.WriteLine(Stringify(Evaluate(expr)));
                break;
            case Stmt.Var(var name, var expr):
                ExecuteVar(name, expr);
                break;
            case Stmt.Block(var stmt):
                ExecuteBlock(stmt, new MyEnvironment(_environment));
                break;

            case Stmt.If(var condition, var thenBranch, var elseBranch):
                ExecuteIf(condition, thenBranch, elseBranch);
                break;

            case Stmt.While(var condition, var body):
                ExecuteWhile(condition, body);
                break;

            case Stmt.Function(var name, var Params, var block):
                ExecuteFunction(name, Params, block);
                break;

            case Stmt.Return(var _, var value):
                ExecuteReturn(value);
                break;

            case Stmt.Class(var name, var superClass, var methods):
                ExecuteClass(name, superClass, methods);
                break;
            default:
                throw new InvalidOperationException("Unknown instruction");
        }
    }

    private void ExecuteClass(Token name, Expr.Variable? superClass, List<Stmt.Function> methods)
    {
        object? SuperClass = null;
        if (superClass != null)
        {
            SuperClass = Evaluate(superClass);
            if (!(SuperClass is LoxClass))
            {
                throw new RuntimeError(superClass.Name, "Superclass must be a class");
            }
        }


        _environment.Define(name.GetLexeme(), null);
        if (superClass != null)
        {
            _environment = new MyEnvironment(_environment);
            _environment.Define("super", SuperClass);
        }

        Dictionary<string, LoxFunction> localMethods = new Dictionary<string, LoxFunction>();

        foreach (Stmt.Function method in methods)
        {
            LoxFunction function = new LoxFunction(method, _environment, method.Name.GetLexeme().Equals("init"));
            localMethods.Add(method.Name.GetLexeme(), function);
        }

        LoxClass klass = new LoxClass(name.GetLexeme(), (LoxClass?)SuperClass, localMethods);

        if (superClass != null)
        {
            _environment = _environment.Enclosing!;
        }
        _environment.Assign(name, klass);

    }

    private void ExecuteReturn(Expr? value)
    {
        object? funValue = null;
        if (value != null)
            funValue = Evaluate(value);

        throw new Return(funValue);
    }

    private void ExecuteFunction(Token name, List<Token> Params, List<Stmt?> block)
    {
        LoxFunction function = new LoxFunction(new Stmt.Function(name, Params, block), _environment, false);
        _environment.Define(name.GetLexeme(), function);
    }

    private void ExecuteWhile(Expr condition, Stmt body)
    {
        while (IsTruthy(Evaluate(condition)))
        {
            Execute(body);
        }
    }

    private void ExecuteIf(Expr condition, Stmt thenBranch, Stmt? elseBranch)
    {
        if (IsTruthy(Evaluate(condition)))
        {
            Execute(thenBranch);
        }
        else if (elseBranch != null)
        {
            Execute(elseBranch);
        }
    }

    public void ExecuteBlock(List<Stmt?> stmts, MyEnvironment environment)
    {
        MyEnvironment previous = _environment;
        try
        {
            _environment = environment;

            foreach (Stmt? stmt in stmts)
            {
                if (stmt == null)
                    continue;
                Execute(stmt);
            }
        }
        finally
        {
            _environment = previous;
        }
    }

    private void ExecuteVar(Token name, Expr? expr)
    {
        object? value = null;
        if (expr != null)
        {
            value = Evaluate(expr);
        }
        _environment.Define(name.GetLexeme(), value);

    }
    private object? Evaluate(Expr expr) => expr switch
    {
        Expr.Literal(var value) => value,
        Expr.Grouping(var inner) => Evaluate(inner),
        Expr.Unary(var op, var right) => EvaluateUnary(op, Evaluate(right)),
        Expr.Binary(var left, var op, var right) => EvaluateBinary(Evaluate(left), op, Evaluate(right)),
        Expr.Variable(var name) => LookUpVariable(name, expr),
        Expr.Assign(var name, var value) => EvaluateAssign(name, Evaluate(value), expr),
        Expr.Logical(Expr left, var op, Expr right) => EvaluateLogicaL(left, op, right),
        Expr.Call(var callee, var paren, var arguments) => EvaluateCall(Evaluate(callee), paren, arguments.Select(Evaluate).ToList()),
        Expr.Get(var Object, var name) => EvaluateGet(Evaluate(Object), name),
        Expr.Set(var Object, var name, var value) => EvaluateSet(Evaluate(Object), name, Evaluate(value)),
        Expr.This(var keyword) => LookUpVariable(keyword, expr),
        Expr.Super => EvaluateSuper((Expr.Super)expr),
        _ => throw new InvalidOperationException("Unknown expression")
    };
    private object? EvaluateSuper(Expr.Super expr)
    {
        int distance = _locals[expr];
        LoxClass? superclass = (LoxClass?)_environment.GetAt(distance, "super");
        LoxInstance? Object = (LoxInstance?)_environment.GetAt(distance - 1, "this");

        if (superclass == null || Object == null)
            return null;

        LoxFunction? method = superclass.FindMethod(expr.Method.GetLexeme());
        if (method == null)
        {
            throw new RuntimeError(expr.Method, $"Undefined property {expr.Method.GetLexeme()}.");
        }
        return method!.Bind(Object);
    }
    private object? EvaluateSet(object? Object, Token name, object? value)
    {
        if (!(Object is LoxInstance))
        {
            throw new RuntimeError(name, "Only instances have fields");
        }
        ((LoxInstance)Object).Set(name, value);
        return value;
    }

    private object? EvaluateGet(object? Object, Token name)
    {
        if (Object is LoxInstance)
        {
            return ((LoxInstance)Object).Get(name);
        }
        throw new RuntimeError(name, "Only instances have properties");
    }
    private object? EvaluateAssign(Token name, object? value, Expr expr)
    {
        int distance;
        if (_locals.TryGetValue(expr, out distance))
        {
            _environment.AssignAt(distance, name, value);
        }
        else
        {
            Globals.Assign(name, value);
        }
        return value;
    }
    private object? EvaluateUnary(Token op, object? right) => (op.GetTokenType(), right) switch
    {
        (TokenType.MINUS, double n) => -n,
        (TokenType.MINUS, _) => throw new RuntimeError(op, "Operand must be a number"),
        (TokenType.BANG, _) => !IsTruthy(right),
        _ => throw new RuntimeError(op, "Unknown unary operand")
    };

    private object? EvaluateBinary(object? left, Token op, object? right) => (op.GetTokenType(), left, right) switch
    {

        (TokenType.EQUAL_EQUAL, _, _) => Equals(left, right),
        (TokenType.BANG_EQUAL, _, _) => !Equals(left, right),

        (TokenType.PLUS, double a, double b) => a + b,
        (TokenType.PLUS, string a, string b) => a + b,
        (TokenType.PLUS, _, _) =>
            throw new RuntimeError(op, "Operands must be two numbers or two strings."),

        (TokenType.MINUS, double a, double b) => a - b,
        (TokenType.STAR, double a, double b) => a * b,
        (TokenType.SLASH, double a, double b) => a / b,

        (TokenType.GREATER, double a, double b) => a > b,
        (TokenType.GREATER_EQUAL, double a, double b) => a >= b,
        (TokenType.LESS, double a, double b) => a < b,
        (TokenType.LESS_EQUAL, double a, double b) => a <= b,

        _ => throw new RuntimeError(op, "Operands must be numbers.")
    };

    private object? EvaluateLogicaL(Expr leftExpr, Token op, Expr right)
    {
        object? left = Evaluate(leftExpr);
        if (op.GetTokenType() == TokenType.OR)
        {
            if (IsTruthy(left))
                return left;
        }
        else
        {
            if (!IsTruthy(left))
                return left;
        }
        return Evaluate(right);
    }
    private object? EvaluateCall(object? callee, Token paren, List<object?> arguments)
    {
        if (!(callee is ILoxCallable))
        {
            throw new RuntimeError(paren, "Can only call functions and classes.");
        }

        ILoxCallable function = (ILoxCallable)callee;

        if (arguments.Count != function.Arity())
        {
            throw new RuntimeError(paren, $"Expected {function.Arity()} arguments but got {arguments.Count}.");
        }

        return function.Call(this, arguments);

    }
    private object? LookUpVariable(Token name, Expr expr)
    {
        int distance;
        if (_locals.TryGetValue(expr, out distance))
        {
            return _environment.GetAt(distance, name.GetLexeme());
        }
        else
        {
            return Globals.Get(name);
        }
    }

    private static bool IsTruthy(object? value) => value switch
    {
        null => false,
        bool b => b,
        _ => true
    };

    private static string Stringify(object? value) => value switch
    {
        null => "nil",
        bool b => b ? "true" : "false",
        double d => d.ToString(CultureInfo.InvariantCulture),
        _ => value.ToString() ?? ""
    };

}