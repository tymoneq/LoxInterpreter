using Microsoft.VisualBasic;

namespace LoxInterpreter.App;


public class Resolver
{
    private enum FunctionType
    {
        NONE,
        FUNCTION,
        INITIALIZER,
        METHOD,
    }

    private enum ClassType
    {
        NONE,
        CLASS,
        SUBCLASS,
    }

    private readonly Interpreter _interpreter;
    private readonly List<Dictionary<string, bool>> _scopes = [];
    private FunctionType currentFunction = FunctionType.NONE;
    private ClassType currentClass = ClassType.NONE;

    public Resolver(Interpreter interpreter)
    {
        _interpreter = interpreter;
    }

    public void Resolve(List<Stmt?> statements)
    {
        foreach (Stmt? stmt in statements)
        {
            if (stmt == null)
                continue;
            Resolve(stmt);
        }
    }


    public void Resolve(Stmt stmt)
    {
        switch (stmt)
        {
            case Stmt.Block(var statements):
                BeginScope();
                Resolve(statements);
                EndScope();
                break;

            case Stmt.Var(var name, var initializer):
                Declare(name);
                if (initializer != null)
                {
                    Resolve(initializer);
                }
                Define(name);
                break;

            case Stmt.Function(var name, var Params, var body):
                Declare(name);
                Define(name);

                ResolveFunction(Params, body, FunctionType.FUNCTION);
                break;

            case Stmt.Expression(var expression):
                Resolve(expression);
                break;

            case Stmt.If(var condition, var thenBranch, var elseBranch):
                Resolve(condition);
                Resolve(thenBranch);
                if (elseBranch != null)
                    Resolve(elseBranch);
                break;

            case Stmt.Print(var expression):
                Resolve(expression);
                break;

            case Stmt.Return(var keyword, var value):
                if (currentFunction == FunctionType.NONE)
                {
                    Lox.Error(keyword, "Can't return from top-level code.");
                }

                if (value != null)
                {
                    if (currentFunction == FunctionType.INITIALIZER)
                    {
                        Lox.Error(keyword, "Can't return a value from an initializer.");
                    }
                    Resolve(value);
                }
                break;

            case Stmt.While(var condition, var body):
                Resolve(condition);
                Resolve(body);
                break;

            case Stmt.Class(var name, var supperClass, var methods):
                ClassType enclosingClass = currentClass;
                currentClass = ClassType.CLASS;

                Declare(name);
                Define(name);

                if (supperClass != null && name.GetLexeme().Equals(supperClass.Name.GetLexeme()))
                {
                    Lox.Error(name, "A class can't inherit from itself");
                }

                if (supperClass != null)
                {
                    currentClass = ClassType.SUBCLASS;
                    Resolve(supperClass);
                }

                if (supperClass != null)
                {
                    BeginScope();
                    _scopes[^1].Add("super", true);

                }

                BeginScope();
                _scopes[^1].Add("this", true);

                foreach (Stmt.Function method in methods)
                {
                    FunctionType declaration = FunctionType.METHOD;
                    if (method.Name.GetLexeme().Equals("init"))
                    {
                        declaration = FunctionType.INITIALIZER;
                    }
                    ResolveFunction(method.Params, method.Body, declaration);
                }

                EndScope();
                currentClass = enclosingClass;
                if (supperClass != null)
                    EndScope();
                break;

            default:
                throw new InvalidOperationException($"Unknown statement: {stmt.GetType().Name}");
        }
    }

    public void Resolve(Expr expr)
    {
        switch (expr)
        {
            case Expr.Variable(var name):
                if (!(_scopes.Count == 0) && _scopes[^1].TryGetValue(name.GetLexeme(), out bool ready) && !ready)
                {
                    Lox.Error(name, "Can't read local variable in its own initializer.");
                }
                ResolveLocal(expr, name);
                break;

            case Expr.Assign(var name, var value):
                Resolve(value);
                ResolveLocal(value, name);
                break;

            case Expr.Binary(var left, _, var right):
                Resolve(left);
                Resolve(right);
                break;

            case Expr.Call(var callee, _, var args):
                Resolve(callee);
                foreach (var arg in args)
                    Resolve(arg);
                break;

            case Expr.Grouping(var expression):
                Resolve(expression);
                break;

            case Expr.Literal:
                break;

            case Expr.Logical(var left, _, var right):
                Resolve(left);
                Resolve(right);
                break;

            case Expr.Unary(_, var right):
                Resolve(right);
                break;

            case Expr.Get(var Object, _):
                Resolve(Object);
                break;

            case Expr.Set(var Object, _, var value):
                Resolve(value);
                Resolve(Object);
                break;

            case Expr.This(var keyword):
                if (currentClass == ClassType.NONE)
                {
                    Lox.Error(keyword, "Can't use 'this' outside of a class");
                }
                ResolveLocal(expr, keyword);
                break;

            case Expr.Super(var keyword, _):
                if (currentClass == ClassType.NONE)
                {
                    Lox.Error(keyword,
                        "Can't use 'super' outside of a class.");
                }
                else if (currentClass != ClassType.SUBCLASS)
                {
                    Lox.Error(keyword,
                        "Can't use 'super' in a class with no superclass.");
                }

                ResolveLocal(expr, keyword);
                break;

            default:
                throw new InvalidOperationException($"Unknown expression: {expr.GetType().Name}");
        }
    }
    private void Declare(Token name)
    {
        if (_scopes.Count == 0)
            return;
        Dictionary<string, bool> scope = _scopes[^1]; // getting last element in the list

        if (scope.ContainsKey(name.GetLexeme()))
        {
            Lox.Error(name, "Already a variable with this name in this scope.");
        }

        scope[name.GetLexeme()] = false;
    }
    private void Define(Token name)
    {
        if (_scopes.Count == 0)
            return;
        _scopes[^1][name.GetLexeme()] = true;
    }

    private void ResolveLocal(Expr expr, Token name)
    {
        for (int i = _scopes.Count - 1; i >= 0; i--)
        {
            if (_scopes[i].ContainsKey(name.GetLexeme()))
            {
                _interpreter.Resolve(expr, _scopes.Count - 1 - i);
                return;
            }
        }
    }

    private void ResolveFunction(List<Token> Params, List<Stmt?> body, FunctionType type)
    {
        FunctionType enclosingFunction = currentFunction;
        currentFunction = type;

        BeginScope();
        foreach (Token param in Params)
        {
            Declare(param);
            Define(param);
        }
        Resolve(body);
        EndScope();

        currentFunction = enclosingFunction;
    }


    private void BeginScope() => _scopes.Add([]);
    private void EndScope() => _scopes.RemoveAt(_scopes.Count - 1);
}