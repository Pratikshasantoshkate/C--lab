using System;
using System.Collections.Generic;

// Token types
enum TokenType
{
    Number, Plus, Minus, Multiply, Divide, LParen, RParen, EOF
}

class Token
{
    public TokenType Type { get; }
    public double Value { get; }
    public Token(TokenType type, double value = 0) { Type = type; Value = value; }
    public override string ToString() => $"Token({Type}, {Value})";
}

// Lexer (tokenizer)
class Lexer
{
    private string text;
    private int pos;

    public Lexer(string text) { this.text = text; pos = 0; }

    private void SkipWhitespace() { while (pos < text.Length && char.IsWhiteSpace(text[pos])) pos++; }

    private Token ReadNumber()
    {
        string num = "";
        while (pos < text.Length && (char.IsDigit(text[pos]) || text[pos] == '.'))
            num += text[pos++];
        return new Token(TokenType.Number, double.Parse(num));
    }

    public Token NextToken()
    {
        SkipWhitespace();
        if (pos >= text.Length) return new Token(TokenType.EOF);

        char c = text[pos];
        if (char.IsDigit(c)) return ReadNumber();

        pos++;
        return c switch
        {
            '+' => new Token(TokenType.Plus),
            '-' => new Token(TokenType.Minus),
            '*' => new Token(TokenType.Multiply),
            '/' => new Token(TokenType.Divide),
            '(' => new Token(TokenType.LParen),
            ')' => new Token(TokenType.RParen),
            _   => throw new Exception($"Unknown character: {c}")
        };
    }

    public List<Token> Tokenize()
    {
        var tokens = new List<Token>();
        Token t;
        do { tokens.Add(t = NextToken()); } while (t.Type != TokenType.EOF);
        return tokens;
    }
}

// Parser & Evaluator (recursive descent)
class Parser
{
    private List<Token> tokens;
    private int pos;

    public Parser(List<Token> tokens) { this.tokens = tokens; pos = 0; }

    private Token Current => tokens[pos];
    private Token Consume(TokenType type)
    {
        if (Current.Type != type) throw new Exception($"Expected {type}, got {Current.Type}");
        return tokens[pos++];
    }

    // Grammar:
    // expr   = term (('+' | '-') term)*
    // term   = factor (('*' | '/') factor)*
    // factor = NUMBER | '(' expr ')' | '-' factor

    public double ParseExpression() => ParseAddSub();

    private double ParseAddSub()
    {
        double result = ParseMulDiv();
        while (Current.Type == TokenType.Plus || Current.Type == TokenType.Minus)
        {
            if (Current.Type == TokenType.Plus) { pos++; result += ParseMulDiv(); }
            else { pos++; result -= ParseMulDiv(); }
        }
        return result;
    }

    private double ParseMulDiv()
    {
        double result = ParseUnary();
        while (Current.Type == TokenType.Multiply || Current.Type == TokenType.Divide)
        {
            if (Current.Type == TokenType.Multiply) { pos++; result *= ParseUnary(); }
            else
            {
                pos++;
                double divisor = ParseUnary();
                if (divisor == 0) throw new DivideByZeroException("Division by zero.");
                result /= divisor;
            }
        }
        return result;
    }

    private double ParseUnary()
    {
        if (Current.Type == TokenType.Minus) { pos++; return -ParsePrimary(); }
        return ParsePrimary();
    }

    private double ParsePrimary()
    {
        if (Current.Type == TokenType.Number)
        {
            double val = Current.Value;
            pos++;
            return val;
        }
        if (Current.Type == TokenType.LParen)
        {
            pos++;
            double val = ParseExpression();
            Consume(TokenType.RParen);
            return val;
        }
        throw new Exception($"Unexpected token: {Current}");
    }
}

class SimpleInterpreter
{
    static double Evaluate(string expression)
    {
        Lexer lexer = new Lexer(expression);
        List<Token> tokens = lexer.Tokenize();
        Parser parser = new Parser(tokens);
        return parser.ParseExpression();
    }

    static void Main()
    {
        Console.WriteLine("=== Simple Math Interpreter ===\n");

        string[] expressions = {
            "2 + 3",
            "10 - 4 * 2",
            "(10 - 4) * 2",
            "3.14 * 2 * 2",
            "100 / 4 / 5",
            "2 + 3 * 4 - 1",
            "(2 + 3) * (4 - 1)",
            "-5 + 10",
            "((2 + 3) * 4) / (1 + 1)",
            "1 + 2 + 3 + 4 + 5"
        };

        foreach (string expr in expressions)
        {
            try
            {
                double result = Evaluate(expr);
                Console.WriteLine($"  {expr,-35} = {result}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"  {expr,-35} => Error: {ex.Message}");
            }
        }

        // Interactive mode
        Console.WriteLine("\n--- Interactive Mode (type 'exit' to quit) ---");
        while (true)
        {
            Console.Write("> ");
            string input = Console.ReadLine();
            if (input?.ToLower() == "exit") break;
            try
            {
                Console.WriteLine($"= {Evaluate(input)}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
            }
        }
    }
}
