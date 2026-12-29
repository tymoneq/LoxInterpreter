# Lox Interpreter

A tree-walk interpreter for the Lox programming language, written in C#. It is based on the jlox interpreter from Robert Nystrom's [Crafting Interpreters](https://craftinginterpreters.com/).

## Features

- Numbers, strings, booleans and `nil`
- Variables with lexical scoping
- `if`/`else`, `while` and `for`
- Functions, recursion and closures
- Classes with initializers, `this`, inheritance and `super`
- A native `clock()` function

## Getting started

You need the [.NET 10 SDK](https://dotnet.microsoft.com/download).

Run a script:

```sh
dotnet run --project LoxInterpreter.App -- path/to/script.lox
```

Start the interactive prompt (exit with Ctrl+D, or Ctrl+Z then Enter on Windows):

```sh
dotnet run --project LoxInterpreter.App
```

## Example

```lox
class Greeter {
  init(name) {
    this.name = name;
  }

  greet() {
    print "Hello, " + this.name + "!";
  }
}

Greeter("Lox").greet(); // Hello, Lox!
```

## Sample scripts

Sample scripts are in [`testScripts`](testScripts). Run one from the repository root:

```sh
dotnet run --project LoxInterpreter.App -- testScripts/testFib.lox
```

Some good ones to start with:

| Script | Shows |
|---|---|
| `testArithmetic.lox` | Operators and precedence |
| `testLogic.lox` | Truthiness, equality, `and`/`or` |
| `testIf.lox` | `if`/`else` chains |
| `testFor.lox`, `testWhile.lox` | Loops |
| `testFunctions.lox`, `testFib.lox` | Functions and recursion |
| `testClosures.lox`, `testCounters.lox` | Closures |
| `testClass.lox`, `testFields.lox` | Classes, methods and fields |
| `testInheritance.lox`, `testSuper.lox` | Inheritance and `super` |
| `testLinkedList.lox` | A small stack built from linked nodes |

Some scripts mark their expected output with `// expect:` comments:

```lox
print 1 + 2 * 3;       // expect: 7
```

## How it works

1. **Scanner** turns source code into tokens.
2. **Parser** builds a syntax tree using recursive descent.
3. **Resolver** works out which scope each variable belongs to and catches some errors before running.
4. **Interpreter** walks the tree and executes it.
