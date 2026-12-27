namespace LoxInterpreter.App;

abstract class Expr
{
    public class Binary : Expr
    {
        public readonly Expr _left;
        public readonly Token _operator;
        public readonly Expr _right;

        public Binary(Expr _left, Token _operator, Expr _right)
        {
            this._left = _left;
            this._operator = _operator;
            this._right = _right;
        }
    }

    public class Grouping : Expr
    {
        public readonly Expr _expression;

        public Grouping(Expr _expression)
        {
            this._expression = _expression;
        }
    }

    public class Literal : Expr
    {
        public readonly Object? _value;

        public Literal(Object? _value)
        {
            this._value = _value;
        }
    }

    public class Unary : Expr
    {
        public readonly Token _operator;
        public readonly Expr _right;

        public Unary(Token _operator, Expr _right)
        {
            this._operator = _operator;
            this._right = _right;
        }
    }

}
