using System;

namespace Calculator;

public static class ShuntingYard
{
    public static ArrayList<string> Convert(ArrayList<string> tokens)
    {
        ArrayList<string> output = new ArrayList<string>();
        ArrayStack<string> operators = new ArrayStack<string>();
        for (int i = 0; i < tokens.Count; i++)
        {
            string token = tokens[i];
            if (IsNumber(token))
            {
                output.Add(token);
            }
            else if (IsFunction(token))
            { 
                operators.Push(token);
            }
            else if (token == ",")
            {
                while (!operators.IsEmpty)
                {
                    if (operators.Peek() == "(")
                    {
                        break;
                    }
                    output.Add(operators.Pop());
                }
                if (operators.IsEmpty)
                    throw new ArithmeticException("Operator stack is empty");
            }
            else if (token == "(")
            {
                operators.Push(token);
            }
            else if (token == ")")
            {
                while (!operators.IsEmpty && operators.Peek() != "(")
                {
                    output.Add(operators.Pop());
                }
                
                if (operators.IsEmpty)
                    throw new ArithmeticException("Operator stack is empty");
                operators.Pop();
                
                if ( !operators.IsEmpty && IsFunction(operators.Peek()))
                {
                    output.Add(operators.Pop());
                }
            }
            else if (IsOperator(token))
            {
                while (!operators.IsEmpty)
                {
                    string stackOperator = operators.Peek();
                    if (stackOperator == "(")
                    {
                        break;
                    }

                    if (IsFunction(stackOperator))
                    {
                        output.Add(operators.Pop());
                        continue;
                    }
                    
                    int highPriority = GetPriority(stackOperator);
                    int actualPriority = GetPriority(token);
                    
                    if ( (highPriority > actualPriority) ||
                         (actualPriority == highPriority && LeftAssociate(token)) ) 
                    {
                        output.Add(operators.Pop());
                        continue;
                    }
                    break;
                }
                operators.Push(token);
            }
            else
            {
                throw new ArgumentException($"Unknown operator {token}");
            }
        }

        while (!operators.IsEmpty)
        {
            string op = operators.Pop();
            if (op == "(" || op == ")")
            {
                throw new ArgumentException("Mismatched parenthesis");
            }
            output.Add(op);
        }
        return output;
    }

    private static bool IsNumber(string token)
    {
        return int.TryParse(token, out _);
    }

    private static bool IsOperator(string token)
    {
        return token == "+" || token == "-" || token == "*" || token == "/" || token == "^";
    }

    private static int GetPriority(string token)
    {
        switch (token)
        {
            case "+":
            case "-":
                return 0;
            
            case "*":
            case "/":
                return 1;
            
            case "^":
                return 2;
            
            default:
                throw new ArgumentException($"Unknown operator: {token}");
        }
    }

    private static bool LeftAssociate(string token)
    {
        return token == "+" || token == "-" || token == "*" || token == "/";
    }
    
    private static bool IsFunction(string token)
    {
        return token == "cos" || token == "sin" || token == "max" || token == "min";
    }
}