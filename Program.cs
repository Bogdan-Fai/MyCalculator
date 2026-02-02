using System;
using System.Collections.Generic;
using System.IO;
using System.Windows.Forms;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace CalculatorApp
{
    static class Program
    {
        private static List<JObject> history = new List<JObject>();
        private static readonly string errorLogPath = "history.log";
        private static readonly string operationLogPath = "history.json";
        private static readonly string consoleHistoryPath = "console_history.json";

        [STAThread]
        static void Main(string[] args)
        {
            // Устанавливаем обработчики исключений для GUI-режима
            if (args.Length == 0 || args[0] != "console")
            {
                Application.SetUnhandledExceptionMode(UnhandledExceptionMode.CatchException);
                Application.ThreadException += (s, e) => LogError("UI Thread Exception", e.Exception);
                AppDomain.CurrentDomain.UnhandledException += (s, e) => 
                    LogError("AppDomain Exception", e.ExceptionObject as Exception);
            }

            try
            {
                if (args.Length > 0 && args[0] == "console")
                {
                    RunConsoleMode();
                }
                else
                {
                    RunGuiMode();
                }
            }
            catch (Exception ex)
            {
                LogError("Fatal application error", ex);
                
                if (args.Length > 0 && args[0] == "console")
                {
                    Console.WriteLine($"Fatal error: {ex.Message}");
                    Console.WriteLine("Press any key to exit...");
                    Console.ReadKey();
                }
                else
                {
                    MessageBox.Show($"Fatal error: {ex.Message}", "Error", 
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private static void RunConsoleMode()
        {
            Console.WriteLine("=== Calculator Console Mode ===");
            Console.WriteLine("Type 'exit' to quit");
            Console.WriteLine();

            ConsoleCalculator.Run();
        }

        private static void RunGuiMode()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new CalculatorForm());
        }

        public static void LogOperation(string operation, double result, bool isConsole = false)
        {
            try
            {
                JObject logEntry = new JObject
                {
                    { "timestamp", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") },
                    { "operation", operation },
                    { "result", result },
                    { "mode", isConsole ? "console" : "gui" }
                };

                history.Add(logEntry);

                if (history.Count > 50) // Увеличим лимит истории
                {
                    history.RemoveAt(0);
                }

                string json = JsonConvert.SerializeObject(logEntry, Formatting.Indented);
                
                // Для консольного режима используем отдельный файл
                string targetFile = isConsole ? consoleHistoryPath : operationLogPath;
                File.AppendAllText(targetFile, json + Environment.NewLine);
            }
            catch (Exception e)
            {
                LogError("Failed to write operation log", e);
                
                // В консольном режиме выводим ошибку в консоль
                if (Environment.UserInteractive && Console.In != null)
                {
                    Console.WriteLine($"Failed to write to log file: {e.Message}");
                }
            }
        }

        public static void LogError(string errorContext, Exception exception = null)
        {
            try
            {
                string logMessage = $"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] {errorContext}";
                
                if (exception != null)
                {
                    logMessage += $"\n   Exception: {exception.GetType().Name}";
                    logMessage += $"\n   Message: {exception.Message}";
                    if (!string.IsNullOrEmpty(exception.StackTrace))
                    {
                        logMessage += $"\n   StackTrace: {exception.StackTrace}";
                    }
                }
                
                logMessage += "\n" + new string('-', 50) + "\n";
                
                File.AppendAllText(errorLogPath, logMessage);
                
                // В консольном режиме также выводим ошибки в консоль
                if (Environment.UserInteractive && Console.In != null)
                {
                    Console.WriteLine($"ERROR: {errorContext}");
                    if (exception != null)
                    {
                        Console.WriteLine($"Details: {exception.Message}");
                    }
                }
            }
            catch (Exception e)
            {
                // Если не удалось записать в лог ошибок, пишем в простой текстовый файл
                try
                {
                    File.AppendAllText("fallback_errors.txt", 
                        $"{DateTime.Now:yyyy-MM-dd HH:mm:ss} - {errorContext}: {e.Message}\n");
                }
                catch
                {
                    // Если и это не получилось, игнорируем
                }
            }
        }

        public static void LogError(string errorMessage)
        {
            LogError(errorMessage, null);
        }
    }
}