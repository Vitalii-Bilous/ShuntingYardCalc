using System;
using Calculator;

Console.Write("Enter your expression: ");
var expression = Console.ReadLine();

if (string.IsNullOrWhiteSpace(expression))
{
    Console.WriteLine("Expression cannot be empty.");
    return;
}

ArrayList<string> tokens = Tokenizer.Tokenize(expression);
ArrayList<string> postfix = ShuntingYard.Convert(tokens);
double result = RpnCalculate.Calculate(postfix);

Console.WriteLine($"Result: {result}");