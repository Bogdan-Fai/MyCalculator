using System;
using System.Globalization;
using System.Collections.Generic;

namespace CalculatorApp
{
    public class ConsoleCalculator
    {
        private static List<string> operationHistory = new List<string>();

        public static void Run()
        {
            bool continueCalculations = true;

            while (continueCalculations)
            {
                try
                {
                    Console.WriteLine();
                    Console.WriteLine("Enter first number (or 'exit' to quit, 'history' to show history):");
                    string input1 = Console.ReadLine();

                    if (string.IsNullOrEmpty(input1) || input1.Trim().ToLower() == "exit")
                    {
                        Console.WriteLine("Goodbye!");
                        break;
                    }

                    if (input1.Trim().ToLower() == "history")
                    {
                        ShowHistory();
                        continue;
                    }

                    if (!double.TryParse(input1, NumberStyles.Any, CultureInfo.InvariantCulture, out double num1))
                    {
                        string errorMsg = $"Invalid first number input: '{input1}'";
                        Console.WriteLine("Error: First number is invalid.");
                        Program.LogError(errorMsg);
                        continue;
                    }

                    // Запрашиваем операцию в цикле, пока не получим корректную
                    string operation = null;
                    bool validOperation = false;

                    while (!validOperation)
                    {
                        Console.WriteLine("Enter operation (+, -, *, /, ^):");
                        operation = Console.ReadLine()?.Trim();

                        if (string.IsNullOrEmpty(operation))
                        {
                            string errorMsg = "Empty operation input";
                            Console.WriteLine("Error: Operation cannot be empty.");
                            Program.LogError(errorMsg);
                            continue;
                        }

                        if (operation.ToLower() == "exit")
                        {
                            Console.WriteLine("Goodbye!");
                            continueCalculations = false;
                            break;
                        }

                        if (operation.ToLower() == "history")
                        {
                            ShowHistory();
                            continue;
                        }

                        if (!IsValidOperation(operation))
                        {
                            string errorMsg = $"Invalid operation: '{operation}'";
                            Console.WriteLine($"Error: Unknown operation '{operation}'");
                            Program.LogError(errorMsg);
                            // Продолжаем цикл, чтобы снова запросить операцию
                            continue;
                        }

                        // Если мы дошли сюда, операция корректна
                        validOperation = true;
                    }

                    // Если пользователь вышел из программы, прерываем выполнение
                    if (!continueCalculations)
                        continue;

                    // Только если операция валидна, запрашиваем второе число
                    Console.WriteLine("Enter second number:");
                    string input2 = Console.ReadLine();

                    if (string.IsNullOrEmpty(input2) || input2.Trim().ToLower() == "exit")
                    {
                        Console.WriteLine("Goodbye!");
                        break;
                    }

                    if (input2.Trim().ToLower() == "history")
                    {
                        ShowHistory();
                        continue;
                    }

                    if (!double.TryParse(input2, NumberStyles.Any, CultureInfo.InvariantCulture, out double num2))
                    {
                        string errorMsg = $"Invalid second number input: '{input2}'";
                        Console.WriteLine("Error: Second number is invalid.");
                        Program.LogError(errorMsg);
                        continue;
                    }

                    double result = PerformOperation(operation, num1, num2);
                    
                    // Проверяем, не было ли ошибки в операции (деление на ноль и т.д.)
                    if (!double.IsNaN(result))
                    {
                        string operationText = $"{num1} {operation} {num2} = {result}";
                        Console.WriteLine($"Result: {operationText}");
                        
                        // Добавляем в историю и логируем
                        operationHistory.Add(operationText);
                        Program.LogOperation($"{num1} {operation} {num2}", result, true);
                    }
                }
                catch (Exception ex)
                {
                    Program.LogError("Unexpected error in console calculator", ex);
                    Console.WriteLine($"An unexpected error occurred: {ex.Message}");
                }

                // Спрашиваем, хочет ли пользователь продолжить (только если не было exit)
                if (!continueCalculations) break;

                Console.WriteLine();
                Console.WriteLine("Perform another calculation? (y/n)");
                string continueChoice = Console.ReadLine()?.Trim().ToLower();

                if (continueChoice == "n" || continueChoice == "no" || continueChoice == "exit")
                {
                    continueCalculations = false;
                    Console.WriteLine("Goodbye!");
                }
                else if (continueChoice != "y" && continueChoice != "yes")
                {
                    string invalidChoiceMsg = $"Invalid continue choice: '{continueChoice}'";
                    Console.WriteLine("Invalid choice. Assuming 'no'. Goodbye!");
                    Program.LogError(invalidChoiceMsg);
                    continueCalculations = false;
                }
            }
        }

        private static void ShowHistory()
        {
            if (operationHistory.Count == 0)
            {
                Console.WriteLine("No operations in history.");
                return;
            }

            Console.WriteLine("Operation History:");
            for (int i = 0; i < operationHistory.Count; i++)
            {
                Console.WriteLine($"{i + 1}. {operationHistory[i]}");
            }
        }

        private static bool IsValidOperation(string operation)
        {
            return operation == "+" || operation == "-" || operation == "*" || 
                   operation == "/" || operation == "^";
        }

        private static double PerformOperation(string operation, double operand1, double operand2)
        {
            try
            {
                double result = 0.0;

                switch (operation)
                {
                    case "+":
                        result = operand1 + operand2;
                        break;
                    case "-":
                        result = operand1 - operand2;
                        break;
                    case "*":
                        result = operand1 * operand2;
                        break;
                    case "/":
                        if (operand2 != 0)
                        {
                            result = operand1 / operand2;
                        }
                        else
                        {
                            string divisionErrorMsg = "Division by zero attempted";
                            Console.WriteLine("Error: Division by zero is not allowed.");
                            Program.LogError(divisionErrorMsg);
                            return double.NaN;
                        }
                        break;
                    case "^":
                        result = Math.Pow(operand1, operand2);
                        break;
                    default:
                        // Эта проверка уже выполнена в IsValidOperation, но на всякий случай оставляем
                        string unknownOpErrorMsg = $"Unknown operation: '{operation}'";
                        Console.WriteLine($"Error: Unknown operation '{operation}'");
                        Program.LogError(unknownOpErrorMsg);
                        return double.NaN;
                }

                return result;
            }
            catch (Exception ex)
            {
                Program.LogError($"PerformOperation failed for {operand1} {operation} {operand2}", ex);
                Console.WriteLine($"Calculation error: {ex.Message}");
                return double.NaN;
            }
        }
    }
}
