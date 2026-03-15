using System;

namespace Calculator;

public static class Tokenizer
{
    public static ArrayList<string> Tokenize(string text)
    {
        ArrayList<string> tokens = new ArrayList<string>();
        string buffer = "";
        for (int i = 0; i < text.Length; i++)
        {
            char symbol = text[i];
            if (char.IsDigit(symbol))
            {
                buffer += symbol;
                continue;
            }

            if (char.IsLetter(symbol))
            {
                buffer += symbol;
                continue;
            }

            if (char.IsWhiteSpace(symbol))
            {
                if (buffer.Length > 0)
                {
                    tokens.Add(buffer);
                    buffer = "";
                }
                continue;
            }
            switch (symbol)
            {
                case '(':
                case ')':
                case '*':
                case '/':
                case '+':
                case '-':
                case '^':
                case ',':
                    if (buffer.Length > 0)
                    {
                        tokens.Add(buffer);
                        buffer = "";
                    }
                    tokens.Add(symbol.ToString());
                    break;
                default:
                    throw new ArgumentException($"Unknown symbol {symbol}");
            }
        }
        if (buffer.Length > 0)
        {
            tokens.Add(buffer);
        }
        return tokens;
    }
}