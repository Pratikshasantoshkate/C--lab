using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;

// Token types for mini language
enum MiniTokenType
{
    Let, Print, If, Else, While,
    Identifier, Number, StringLiteral,
    Assign, Plus, Minus, Multiply, Divide, Modulo,
    Equal, NotEqual, Less, Greater, LessEq, GreaterEq,
    And, Or, Not,
    LParen, RParen, LBrace, RBrace, Semicolon,
    EOF
}

class MiniToken
{
    public MiniTokenType Type { get; }
    public string Value { get; }
    public int Line { get; }

    public MiniToken(MiniTokenType type, string value, int line)
    {
        Type = type; Value = value; Line = line;
    }

    public override string ToString() => $"[{Type}:{Value}]";
}

// Lexer for mini language
class MiniLexer
{
    private string source;
    private int pos, line = 1;

    private static readonly Dictionary<string, MiniTokenType> keywords = new()
    {
        ["let"] = MiniTokenType.Let,
        ["print"] = MiniTokenType.Print,
        ["if"] = MiniTokenType.If,
        ["else"] = MiniTokenType.Else,
        ["while"] = MiniTokenType.While,
    };

    public MiniLexer(string source) => this.source = source;

    private char Current => pos < source.Length ? source[pos] : '\0';
    private char Peek(int offset = 1) => pos + offset < source.Length ? source[pos + offset] : '\0';

    public List<MiniToken> Tokenize()
    {
        var tokens = new List<MiniToken>();
        while (pos < source.Length)
        {
            SkipWhitespaceAndComments();
            if (pos >= source.Length) break;

            int startLine = line;
            char c = Current;

            if (char.IsLetter(c) || c == '_')
            {
                string word = ReadWhile(ch => char.IsLetterOrDigit(ch) || ch == '_');
                tokens.Add(new MiniToken(keywords.GetValueOrDefault(word, MiniTokenType.Identifier), word, startLine));
            }
            else if (char.IsDigit(c))
            {
                string num = ReadWhile(ch => char.IsDigit(ch) || ch == '.');
                tokens.Add(new MiniToken(MiniTokenType.Number, num, startLine));
            }
            else if (c == '"')
            {
                pos++;
                string str = ReadWhile(ch => ch != '"');
                pos++; // closing "
                tokens.Add(new MiniToken(MiniTokenType.StringLiteral, str, startLine));
            }
            else
            {
                var (type, val) = ReadOperator();
                tokens.Add(new MiniToken(type, val, startLine));
            }
        }
        tokens.Add(new MiniToken(MiniTokenType.EOF, "", line));
        return tokens;
    }

    private (MiniTokenType, string) ReadOperator()
    {
        char c = Current; pos++;
        return (c, Current) switch
        {
            ('=', '=') => Advance(MiniTokenType.Equal, "=="),
            ('!', '=') => Advance(MiniTokenType.NotEqual, "!="),
            ('<', '=') => Advance(MiniTokenType.LessEq, "<="),
            ('>', '=') => Advance(MiniTokenType.GreaterEq, ">="),
            ('&', '&') => Advance(MiniTokenType.And, "&&"),
            ('|', '|') => Advance(MiniTokenType.Or, "||"),
            _ => c switch
            {
                '=' => (MiniTokenType.Assign, "="),
                '+' => (MiniTokenType.Plus, "+"),
                '-' => (MiniTokenType.Minus, "-"),
                '*' => (MiniTokenType.Multiply, "*"),
                '/' => (MiniTokenType.Divide, "/"),
                '%' => (MiniTokenType.Modulo, "%"),
                '<' => (MiniTokenType.Less, "<"),
                '>' => (MiniTokenType.Greater, ">"),
                '!' => (MiniTokenType.Not, "!"),
                '(' => (MiniTokenType.LParen, "("),
                ')' => (MiniTokenType.RParen, ")"),
                '{' => (MiniTokenType.LBrace, "{"),
                '}' => (MiniTokenType.RBrace, "}"),
                ';' => (MiniTokenType.Semicolon, ";"),
                _ => throw new Exception($"Unknown char '{c}' at line {line}")
            }
        };
    }

    private (MiniTokenType, string) Advance(MiniTokenType type, string val) { pos++; return (type, val); }

    private string ReadWhile(Func<char, bool> pred)
    {
        int start = pos;
        while (pos < source.Length && pred(source[pos])) pos++;
        return source[start..pos];
    }

    private void SkipWhitespaceAndComments()
    {
        while (pos < source.Length)
        {
            if (source[pos] == '\n') { line++; pos++; }
            else if (char.IsWhiteSpace(source[pos])) pos++;
            else if (pos + 1 < source.Length && source[pos] == '/' && source[pos + 1] == '/')
            {
                while (pos < source.Length && source[pos] != '\n') pos++;
            }
            else break;
        }
    }
}

// Simple interpreter for mini language
class MiniInterpreter
{
    private List<MiniToken> tokens;
    private int pos;
    private Dictionary<string, object> variables = new Dictionary<string, object>();

    public MiniInterpreter(List<MiniToken> tokens) => this.tokens = tokens;

    private MiniToken Current => tokens[pos];
    private MiniToken Consume() => tokens[pos++];
    private MiniToken Expect(MiniTokenType type)
    {
        if (Current.Type != type) throw new Exception($"Expected {type}, got {Current.Type} '{Current.Value}' at line {Current.Line}");
        return Consume();
    }

    public void Run()
    {
        while (Current.Type != MiniTokenType.EOF)
            ExecuteStatement();
    }

    private void ExecuteStatement()
    {
        switch (Current.Type)
        {
            case MiniTokenType.Let:    ExecuteLet(); break;
            case MiniTokenType.Print:  ExecutePrint(); break;
            case MiniTokenType.If:     ExecuteIf(); break;
            case MiniTokenType.While:  ExecuteWhile(); break;
            default: throw new Exception($"Unexpected token: {Current}");
        }
    }

    private void ExecuteLet()
    {
        Consume(); // let
        string name = Expect(MiniTokenType.Identifier).Value;
        Expect(MiniTokenType.Assign);
        object value = EvalExpression();
        Expect(MiniTokenType.Semicolon);
        variables[name] = value;
    }

    private void ExecutePrint()
    {
        Consume(); // print
        Expect(MiniTokenType.LParen);
        object value = EvalExpression();
        Expect(MiniTokenType.RParen);
        Expect(MiniTokenType.Semicolon);
        Console.WriteLine($"  > {value}");
    }

    private void ExecuteIf()
    {
        Consume(); // if
        Expect(MiniTokenType.LParen);
        bool condition = IsTruthy(EvalExpression());
        Expect(MiniTokenType.RParen);
        Expect(MiniTokenType.LBrace);

        if (condition)
        {
            while (Current.Type != MiniTokenType.RBrace) ExecuteStatement();
            Consume(); // }
            if (Current.Type == MiniTokenType.Else) { Consume(); SkipBlock(); }
        }
        else
        {
            SkipBlock();
            if (Current.Type == MiniTokenType.Else)
            {
                Consume();
                Expect(MiniTokenType.LBrace);
                while (Current.Type != MiniTokenType.RBrace) ExecuteStatement();
                Consume();
            }
        }
    }

    private void ExecuteWhile()
    {
        Consume(); // while
        int condPos = pos;
        Expect(MiniTokenType.LParen);
        bool condition = IsTruthy(EvalExpression());
        Expect(MiniTokenType.RParen);

        if (!condition) { SkipBlock(); return; }

        int bodyStart = pos;
        Expect(MiniTokenType.LBrace);
        while (condition)
        {
            pos = bodyStart + 1;
            while (Current.Type != MiniTokenType.RBrace) ExecuteStatement();
            pos = condPos;
            Expect(MiniTokenType.LParen);
            condition = IsTruthy(EvalExpression());
            Expect(MiniTokenType.RParen);
        }
        pos = bodyStart;
        SkipBlock();
    }

    private void SkipBlock()
    {
        Expect(MiniTokenType.LBrace);
        int depth = 1;
        while (depth > 0)
        {
            if (Current.Type == MiniTokenType.LBrace) depth++;
            else if (Current.Type == MiniTokenType.RBrace) depth--;
            Consume();
        }
    }

    private object EvalExpression() => EvalOr();

    private object EvalOr()
    {
        object left = EvalAnd();
        while (Current.Type == MiniTokenType.Or)
        {
            Consume();
            object right = EvalAnd();
            left = IsTruthy(left) || IsTruthy(right);
        }
        return left;
    }

    private object EvalAnd()
    {
        object left = EvalComparison();
        while (Current.Type == MiniTokenType.And)
        {
            Consume();
            object right = EvalComparison();
            left = IsTruthy(left) && IsTruthy(right);
        }
        return left;
    }

    private object EvalComparison()
    {
        object left = EvalAddSub();
        while (Current.Type is MiniTokenType.Equal or MiniTokenType.NotEqual
            or MiniTokenType.Less or MiniTokenType.Greater
            or MiniTokenType.LessEq or MiniTokenType.GreaterEq)
        {
            var op = Consume().Type;
            object right = EvalAddSub();
            left = op switch
            {
                MiniTokenType.Equal     => Equals(left, right),
                MiniTokenType.NotEqual  => !Equals(left, right),
                MiniTokenType.Less      => ToDouble(left) < ToDouble(right),
                MiniTokenType.Greater   => ToDouble(left) > ToDouble(right),
                MiniTokenType.LessEq    => ToDouble(left) <= ToDouble(right),
                MiniTokenType.GreaterEq => ToDouble(left) >= ToDouble(right),
                _ => false
            };
        }
        return left;
    }

    private object EvalAddSub()
    {
        object left = EvalMulDiv();
        while (Current.Type is MiniTokenType.Plus or MiniTokenType.Minus)
        {
            var op = Consume().Type;
            object right = EvalMulDiv();
            if (op == MiniTokenType.Plus && (left is string || right is string))
                left = $"{left}{right}";
            else
                left = op == MiniTokenType.Plus ? ToDouble(left) + ToDouble(right) : ToDouble(left) - ToDouble(right);
        }
        return left;
    }

    private object EvalMulDiv()
    {
        object left = EvalUnary();
        while (Current.Type is MiniTokenType.Multiply or MiniTokenType.Divide or MiniTokenType.Modulo)
        {
            var op = Consume().Type;
            object right = EvalUnary();
            left = op switch
            {
                MiniTokenType.Multiply => ToDouble(left) * ToDouble(right),
                MiniTokenType.Divide   => ToDouble(left) / ToDouble(right),
                MiniTokenType.Modulo   => ToDouble(left) % ToDouble(right),
                _ => left
            };
        }
        return left;
    }

    private object EvalUnary()
    {
        if (Current.Type == MiniTokenType.Minus) { Consume(); return -ToDouble(EvalPrimary()); }
        if (Current.Type == MiniTokenType.Not)   { Consume(); return !IsTruthy(EvalPrimary()); }
        return EvalPrimary();
    }

    private object EvalPrimary()
    {
        if (Current.Type == MiniTokenType.Number)
            return double.Parse(Consume().Value);
        if (Current.Type == MiniTokenType.StringLiteral)
            return Consume().Value;
        if (Current.Type == MiniTokenType.Identifier)
        {
            string name = Consume().Value;
            return variables.TryGetValue(name, out object val) ? val
                : throw new Exception($"Undefined variable: {name}");
        }
        if (Current.Type == MiniTokenType.LParen)
        {
            Consume();
            object val = EvalExpression();
            Expect(MiniTokenType.RParen);
            return val;
        }
        throw new Exception($"Unexpected token in expression: {Current}");
    }

    private double ToDouble(object v) => v is double d ? d : double.Parse(v.ToString());
    private bool IsTruthy(object v) => v switch
    {
        bool b   => b,
        double d => d != 0,
        string s => s.Length > 0,
        _        => v != null
    };
}

class MiniCompilerApp
{
    static void Main()
    {
        Console.WriteLine("=== Mini Language Interpreter ===\n");

        string program = @"
// Variables and arithmetic
let x = 10;
let y = 3;
let sum = x + y;
let product = x * y;
print(sum);
print(product);

// String concatenation
let name = ""World"";
let greeting = ""Hello, "" + name + ""!"";
print(greeting);

// Conditionals
let score = 85;
if (score >= 90) {
    print(""Grade: A"");
} else {
    if (score >= 80) {
        print(""Grade: B"");
    } else {
        print(""Grade: C"");
    }
}

// While loop
let i = 1;
let total = 0;
while (i <= 5) {
    let total = total + i;
    let i = i + 1;
}
print(total);
";

        Console.WriteLine("Program:");
        Console.WriteLine(program);
        Console.WriteLine("Output:");

        try
        {
            MiniLexer lexer = new MiniLexer(program);
            List<MiniToken> tokens = lexer.Tokenize();
            MiniInterpreter interpreter = new MiniInterpreter(tokens);
            interpreter.Run();
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}
