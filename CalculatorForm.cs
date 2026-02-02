using System;
using System.Collections.Generic;
using System.Windows.Forms;
using System.Text.RegularExpressions;

namespace CalculatorApp
{
    public partial class CalculatorForm : Form
    {
        private List<string> history = new List<string>();
        private string currentInput = string.Empty;
        private char currentOperation = '\0';
        private bool lastInputWasOperation = false;

        public CalculatorForm()
        {
            try
            {
                InitializeComponent();
            }
            catch (Exception ex)
            {
                Program.LogError("Form initialization failed", ex);
                throw;
            }
        }

        private void InitializeComponent()
        {
            this.Text = "Calculator";
            this.Size = new System.Drawing.Size(300, 400);

            try
            {
                // Create and configure controls
                TextBox textBox = new TextBox();
                textBox.Location = new System.Drawing.Point(10, 10);
                textBox.Size = new System.Drawing.Size(260, 30);
                textBox.Name = "textBox";
                textBox.ReadOnly = true;
                this.Controls.Add(textBox);

                // Create number buttons
                for (int i = 0; i < 10; i++)
                {
                    Button button = new Button();
                    button.Text = i.ToString();
                    button.Size = new System.Drawing.Size(60, 30);
                    button.Location = new System.Drawing.Point(10 + (i % 3) * 70, 50 + (i / 3) * 40);
                    button.Click += new EventHandler(this.NumberButton_Click);
                    this.Controls.Add(button);
                }

                // Create operation buttons
                CreateOperationButton("+", new System.Drawing.Point(10, 250), this.OperationButton_Click);
                CreateOperationButton("-", new System.Drawing.Point(80, 250), this.OperationButton_Click);
                CreateOperationButton("*", new System.Drawing.Point(150, 250), this.OperationButton_Click);
                CreateOperationButton("/", new System.Drawing.Point(220, 250), this.OperationButton_Click);
                CreateOperationButton("^", new System.Drawing.Point(10, 290), this.OperationButton_Click);

                // Create other buttons
                CreateButton("=", new System.Drawing.Point(80, 290), new System.Drawing.Size(190, 30), this.EqualsButton_Click);
                CreateButton("History", new System.Drawing.Point(80, 330), new System.Drawing.Size(190, 30), this.Button_History_Click);
                CreateButton("C", new System.Drawing.Point(220, 50), new System.Drawing.Size(60, 30), this.ClearButton_Click);
                CreateButton("CE", new System.Drawing.Point(220, 90), new System.Drawing.Size(60, 30), this.ClearEntryButton_Click);
            }
            catch (Exception ex)
            {
                Program.LogError("UI controls initialization failed", ex);
                throw;
            }
        }

        private void CreateOperationButton(string text, System.Drawing.Point location, EventHandler eventHandler)
        {
            try
            {
                Button button = new Button();
                button.Text = text;
                button.Location = location;
                button.Size = new System.Drawing.Size(60, 30);
                button.Click += eventHandler;
                this.Controls.Add(button);
            }
            catch (Exception ex)
            {
                Program.LogError($"Failed to create operation button: {text}", ex);
                throw;
            }
        }

        private void CreateButton(string text, System.Drawing.Point location, System.Drawing.Size size, EventHandler eventHandler)
        {
            try
            {
                Button button = new Button();
                button.Text = text;
                button.Location = location;
                button.Size = size;
                button.Click += eventHandler;
                this.Controls.Add(button);
            }
            catch (Exception ex)
            {
                Program.LogError($"Failed to create button: {text}", ex);
                throw;
            }
        }

        private void NumberButton_Click(object sender, EventArgs e)
        {
            try
            {
                Button button = (Button)sender;
                TextBox textBox = (TextBox)this.Controls["textBox"];
                currentInput += button.Text;
                textBox.Text = currentInput;
                lastInputWasOperation = false;
            }
            catch (Exception ex)
            {
                Program.LogError("Number button click handler failed", ex);
                MessageBox.Show("Ошибка при вводе числа.");
            }
        }

        private void OperationButton_Click(object sender, EventArgs e)
        {
            try
            {
                Button button = (Button)sender;
                TextBox textBox = (TextBox)this.Controls["textBox"];
                
                // Проверяем, не была ли предыдущая введенная клавиша операцией
                if (lastInputWasOperation)
                {
                    string errorMsg = $"Two operations in a row detected: '{currentOperation}' and '{button.Text[0]}'";
                    Program.LogError(errorMsg);
                    MessageBox.Show("Ошибка: две операции подряд. Введите число между операциями.", "Ошибка ввода");
                    return;
                }
                
                currentOperation = button.Text[0];
                currentInput += " " + button.Text + " ";
                textBox.Text = currentInput;
                lastInputWasOperation = true;
            }
            catch (Exception ex)
            {
                Program.LogError("Operation button click handler failed", ex);
                MessageBox.Show("Ошибка при выборе операции.");
            }
        }

        private void EqualsButton_Click(object sender, EventArgs e)
        {
            TextBox textBox = (TextBox)this.Controls["textBox"];

            try
            {
                if (string.IsNullOrEmpty(currentInput))
                {
                    string errorMsg = "Empty input for calculation";
                    Program.LogError(errorMsg);
                    MessageBox.Show("Введите выражение для вычисления.");
                    return;
                }

                // Проверяем, нет ли двух операций подряд в выражении
                if (HasConsecutiveOperations(currentInput))
                {
                    string errorMsg = $"Consecutive operations detected in: '{currentInput}'";
                    Program.LogError(errorMsg);
                    MessageBox.Show("Ошибка: в выражении обнаружены две операции подряд.", "Ошибка ввода");
                    return;
                }

                string[] parts = currentInput.Split(' ');
                if (parts.Length < 3)
                {
                    string errorMsg = $"Invalid input format: '{currentInput}'";
                    Program.LogError(errorMsg);
                    MessageBox.Show("Неверный формат ввода. Используйте: число операция число");
                    return;
                }

                if (!double.TryParse(parts[0], out double operand1))
                {
                    string errorMsg = $"Failed to parse first operand: '{parts[0]}'";
                    Program.LogError(errorMsg);
                    MessageBox.Show("Ошибка: первое число введено некорректно.");
                    return;
                }

                if (!double.TryParse(parts[2], out double operand2))
                {
                    string errorMsg = $"Failed to parse second operand: '{parts[2]}'";
                    Program.LogError(errorMsg);
                    MessageBox.Show("Ошибка: второе число введено некорректно.");
                    return;
                }

                double result = PerformOperation(currentOperation, operand1, operand2);
                textBox.Text = "Result: " + result;
                Program.LogOperation($"{operand1} {currentOperation} {operand2}", result, false);
                history.Add($"{operand1} {currentOperation} {operand2} = {result}");
                currentInput = string.Empty;
                currentOperation = '\0';
                lastInputWasOperation = false;
            }
            catch (DivideByZeroException ex)
            {
                string errorMsg = "Division by zero attempted in GUI";
                Program.LogError(errorMsg, ex);
                MessageBox.Show("Ошибка: деление на ноль.");
            }
            catch (Exception ex)
            {
                Program.LogError("Calculation error in GUI", ex);
                MessageBox.Show($"Ошибка вычисления: {ex.Message}");
            }
        }

        private bool HasConsecutiveOperations(string input)
        {
            // Проверяем, есть ли в строке две операции подряд
            string[] parts = input.Split(' ');
            for (int i = 0; i < parts.Length - 1; i++)
            {
                if (IsOperation(parts[i]) && IsOperation(parts[i + 1]))
                {
                    return true;
                }
            }
            return false;
        }

        private bool IsOperation(string text)
        {
            return text == "+" || text == "-" || text == "*" || text == "/" || text == "^";
        }

        private void Button_History_Click(object sender, EventArgs e)
        {
            try
            {
                string historyText = history.Count > 0 
                    ? string.Join(Environment.NewLine, history) 
                    : "История пуста";
                MessageBox.Show(historyText, "History");
            }
            catch (Exception ex)
            {
                Program.LogError("History button click failed", ex);
                MessageBox.Show("Ошибка при отображении истории.");
            }
        }

        private void ClearButton_Click(object sender, EventArgs e)
        {
            try
            {
                currentInput = string.Empty;
                currentOperation = '\0';
                TextBox textBox = (TextBox)this.Controls["textBox"];
                textBox.Text = string.Empty;
                lastInputWasOperation = false;
            }
            catch (Exception ex)
            {
                Program.LogError("Clear button failed", ex);
            }
        }

        private void ClearEntryButton_Click(object sender, EventArgs e)
        {
            try
            {
                if (!string.IsNullOrEmpty(currentInput))
                {
                    TextBox textBox = (TextBox)this.Controls["textBox"];
                    currentInput = string.Empty;
                    textBox.Text = string.Empty;
                    lastInputWasOperation = false;
                }
            }
            catch (Exception ex)
            {
                Program.LogError("Clear Entry button failed", ex);
            }
        }

        private double PerformOperation(char operation, double operand1, double operand2)
        {
            try
            {
                double result = 0.0;

                switch (operation)
                {
                    case '+':
                        result = operand1 + operand2;
                        break;
                    case '-':
                        result = operand1 - operand2;
                        break;
                    case '*':
                        result = operand1 * operand2;
                        break;
                    case '/':
                        if (operand2 != 0)
                        {
                            result = operand1 / operand2;
                        }
                        else
                        {
                            throw new DivideByZeroException("Division by zero");
                        }
                        break;
                    case '^':
                        result = Math.Pow(operand1, operand2);
                        break;
                    default:
                        throw new ArgumentException($"Invalid operator: {operation}");
                }

                return result;
            }
            catch (Exception ex)
            {
                Program.LogError($"PerformOperation failed for {operand1} {operation} {operand2}", ex);
                throw;
            }
        }
    }
}