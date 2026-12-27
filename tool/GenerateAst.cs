using System.Text;

namespace LoxInterpreter.tool;

public class GenerateAst
{
    public static void Main(string[] args)
    {
        if (args.Length != 1)
        {
            Console.Error.WriteLine("Usage: generate_ast <output directory>");
            Environment.Exit(64);
        }
        string outputDir = args[0];
        DefineAst(outputDir, "Expr", [
        "Binary   : Expr _left, Token _operator, Expr _right",
        "Grouping : Expr _expression",
        "Literal  : Object? _value",
        "Unary    : Token _operator, Expr _right"
        ]
        );
    }
    private static void DefineAst(string outputDir, string baseName, List<string> types)
    {
        string path = Path.Join(outputDir, baseName + ".cs");
        using var writer = new StreamWriter(path, append: false, Encoding.UTF8);
        writer.WriteLine("namespace LoxInterpreter.App;");
        writer.WriteLine();
        writer.WriteLine($"abstract class {baseName} {{");

        foreach (string type in types)
        {
            string className = type.Split(":")[0].Trim();
            string fields = type.Split(":")[1].Trim();
            DefineType(writer, baseName, className, fields);
        }

        writer.WriteLine("}");
    }
    private static void DefineType(StreamWriter writer, string baseName, string className, string fieldsList)
    {
        writer.WriteLine($"    public class {className} : {baseName}");
        writer.WriteLine("  {");

        string[] fields = fieldsList.Split(", ");
        foreach (string field in fields)
        {
            writer.WriteLine($"     public readonly {field};");
        }
        writer.WriteLine();

        writer.WriteLine($"      public {className}({fieldsList})");
        writer.WriteLine("      {");

        foreach (string field in fields)
        {
            string name = field.Split(" ")[1];
            writer.WriteLine($"        this.{name} = {name};");
        }
        writer.WriteLine("      }");
        writer.WriteLine("  }");
        writer.WriteLine();


    }
};
