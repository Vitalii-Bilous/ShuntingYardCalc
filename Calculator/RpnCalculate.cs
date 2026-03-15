using System;

namespace Calculator;

public static class RpnCalculate
{
    public static double Calculate(ArrayList<string> rpnTokens)
    {
        ArrayStack<double> operands = new ArrayStack<double>();

        for (int i = 0; i < rpnTokens.Count; i++)
        {
            string token = rpnTokens[i];
            if (double.TryParse(token, out double number))
            {
                operands.Push(number);
            }
            else if (IsOperator(token))
            {
                if (operands.Count < 2)
                    throw new ArgumentException($"Incorrect expression");
                
                double rightOperand = operands.Pop();
                double leftOperand = operands.Pop();
                
                double result = CalculateOperation(leftOperand, rightOperand, token);
                operands.Push(result);
            }
            
            else  if (IsFunction(token))
            {
                double result = CalculateFunction(token, operands);
                operands.Push(result);
            }
            else
            {
                throw new ArgumentException($"Unknown operator: {token}");
            }
        }
        return operands.Pop();
    }

    private static bool IsOperator(string token)
    {
        return token == "+" || token == "-" || token == "*" || token == "/" || token == "^";
    }
    
    private static bool IsFunction(string token)
    {
        return token == "cos" || token == "sin" || token == "max" || token == "min";
    }

    private static double CalculateOperation(double leftOperand, double rightOperand, string token)
    {
        switch (token)
        {
            case "+":
                return leftOperand + rightOperand;
            case "-":
                return leftOperand - rightOperand;
            case "*":
                return leftOperand * rightOperand;
            case "/":
                return leftOperand / rightOperand;
            case "^":
                return (int) Math.Pow(leftOperand, rightOperand);
            
            default:
                throw new ArgumentException($"Unknown operator: {token}");
        }
    }

    private static double CalculateFunction(string token, ArrayStack<double> operands)
    {
        switch (token)
        {
            case "cos":
                return Math.Cos(operands.Pop());
            case "sin":
                return Math.Sin(operands.Pop());
            case "max":
                double maxFirstOperand  = operands.Pop();
                double maxSecondOperand = operands.Pop();
                return  Math.Max(maxFirstOperand, maxSecondOperand);
            case "min":
                double minFirstOperand  = operands.Pop();
                double minSecondOperand = operands.Pop();
                return Math.Min(minFirstOperand, minSecondOperand);
            
            default:
                throw new ArgumentException($"Unknown operator: {token}");
        }
    }
}
