using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Diagnostics;
using System.Text;

namespace LinqExceptionHandlingReport
{
    /// <summary>
    /// Лабораторная работа: Обработка исключений в LINQ и PLINQ
    /// </summary>
    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;
            Console.Title = "LINQ & PLINQ Exception Handling Lab";

            PrintHeader();

            // Задание 1: LINQ с обработкой исключений
            LinqStringToIntConversion();

            Console.WriteLine("\n" + new string('=', 80) + "\n");

            // Задание 2: PLINQ для вычисления суммы
            PlinqDivisionSumCalculation();

            Console.WriteLine("\n" + new string('=', 80));
            Console.WriteLine("\n📄 Отчет сформирован. Нажмите любую клавишу для выхода...");
            Console.ReadKey();
        }

        static void PrintHeader()
        {
            Console.WriteLine(new string('=', 80));
            Console.WriteLine("Лабораторная работа: Обработка исключений в LINQ и PLINQ");
            Console.WriteLine(new string('=', 80));
            Console.WriteLine($"Выполнил: Студент группы [Ваша группа]");
            Console.WriteLine($"Дата: {DateTime.Now:dd.MM.yyyy}");
            Console.WriteLine(new string('=', 80));
        }

        /// <summary>
        /// Задание 1: Преобразование массива строк в числа с обработкой ошибок
        /// </summary>
        static void LinqStringToIntConversion()
        {
            Console.WriteLine("\n📌 ЗАДАНИЕ 1: LINQ запрос с обработкой исключений");
            Console.WriteLine(new string('─', 80));
            Console.WriteLine("Условие: Преобразовать массив строк в числа, используя метод int.Parse()");
            Console.WriteLine("Обработать исключения при преобразовании нечисловых строк\n");

            // Тестовые данные
            string[] inputData = new string[]
            {
                "123",          // Валидное число
                "456",          // Валидное число
                "abc",          // FormatException
                "789",          // Валидное число
                "9999999999",   // OverflowException
                "def",          // FormatException
                "0",            // Валидное число
                "-42",          // Валидное число
                "3.14",         // FormatException (дробное)
                "100",          // Валидное число
                "xyz",          // FormatException
                "2147483648"    // OverflowException (больше int.MaxValue)
            };

            Console.WriteLine("📊 Исходные данные:");
            Console.WriteLine("┌──────┬─────────────────────────────┐");
            Console.WriteLine("│ Индекс│ Значение                     │");
            Console.WriteLine("├──────┼─────────────────────────────┤");
            for (int i = 0; i < inputData.Length; i++)
            {
                Console.WriteLine($"│ {i,4} │ \"{inputData[i]}\" {new string(' ', 25 - inputData[i].Length)}│");
            }
            Console.WriteLine("└──────┴─────────────────────────────┘");

            // ========== МЕТОД 1: Безопасное преобразование с TryParse ==========
            Console.WriteLine("\n" + new string('─', 80));
            Console.WriteLine("🔹 МЕТОД 1: Безопасное преобразование с int.TryParse()");
            Console.WriteLine("Преимущества: нет исключений, высокая производительность\n");

            var safeResult = inputData
                .Select((str, index) => new { Index = index, Original = str })
                .Select(item => new
                {
                    item.Index,
                    item.Original,
                    IsSuccess = int.TryParse(item.Original, out int number),
                    Number = number
                })
                .ToList();

            Console.WriteLine("┌──────┬──────────────────┬────────────┬─────────────┬──────────────────────┐");
            Console.WriteLine("│ Индекс│ Исходная строка   │ Успех      │ Результат   │ Тип ошибки           │");
            Console.WriteLine("├──────┼──────────────────┼────────────┼─────────────┼──────────────────────┤");

            foreach (var item in safeResult)
            {
                string errorType = "";
                if (!item.IsSuccess)
                {
                    if (!item.Original.All(char.IsDigit) && !item.Original.StartsWith("-"))
                        errorType = "FormatException";
                    else if (item.Original.Length > 10 || (item.Original.Length == 10 && item.Original.CompareTo("2147483647") > 0))
                        errorType = "OverflowException";
                    else
                        errorType = "ParseError";
                }

                Console.WriteLine($"│ {item.Index,4} │ {item.Original,-16} │ {(item.IsSuccess ? "Да" : "Нет"),-10} │ {item.Number,11} │ {errorType,-20} │");
            }
            Console.WriteLine("└──────┴──────────────────┴────────────┴─────────────┴──────────────────────┘");

            var validNumbers = safeResult.Where(x => x.IsSuccess).Select(x => x.Number).ToList();
            Console.WriteLine($"\n✅ Статистика: Успешно преобразовано {validNumbers.Count} из {inputData.Length} элементов");
            Console.WriteLine($"✅ Валидные числа: [{string.Join(", ", validNumbers)}]");

            // ========== МЕТОД 2: Обработка исключений через try-catch ==========
            Console.WriteLine("\n" + new string('─', 80));
            Console.WriteLine("🔹 МЕТОД 2: Преобразование с явной обработкой исключений");
            Console.WriteLine("Используется try-catch внутри Select (только для демонстрации)\n");

            var resultWithExceptions = new List<(int Index, string Original, int? Result, string ErrorType, string ErrorMessage)>();

            for (int i = 0; i < inputData.Length; i++)
            {
                try
                {
                    int number = int.Parse(inputData[i]);
                    resultWithExceptions.Add((i, inputData[i], number, null, null));
                }
                catch (FormatException ex)
                {
                    resultWithExceptions.Add((i, inputData[i], null, "FormatException", ex.Message));
                }
                catch (OverflowException ex)
                {
                    resultWithExceptions.Add((i, inputData[i], null, "OverflowException", ex.Message));
                }
                catch (ArgumentNullException ex)
                {
                    resultWithExceptions.Add((i, inputData[i], null, "ArgumentNullException", ex.Message));
                }
                catch (Exception ex)
                {
                    resultWithExceptions.Add((i, inputData[i], null, "Exception", ex.Message));
                }
            }

            Console.WriteLine("┌──────┬──────────────────┬─────────────┬────────────────────┬─────────────────────────────────┐");
            Console.WriteLine("│ Индекс│ Исходная строка   │ Результат   │ Тип ошибки         │ Сообщение                       │");
            Console.WriteLine("├──────┼──────────────────┼─────────────┼────────────────────┼─────────────────────────────────┤");

            foreach (var item in resultWithExceptions)
            {
                string resultStr = item.Result.HasValue ? item.Result.Value.ToString() : "ОШИБКА";
                string errorTypeStr = item.ErrorType ?? "—";
                string errorMsg = item.ErrorMessage != null ?
                    (item.ErrorMessage.Length > 31 ? item.ErrorMessage.Substring(0, 28) + "..." : item.ErrorMessage) : "—";

                Console.WriteLine($"│ {item.Index,4} │ {item.Original,-16} │ {resultStr,11} │ {errorTypeStr,-18} │ {errorMsg,-31} │");
            }
            Console.WriteLine("└──────┴──────────────────┴─────────────┴────────────────────┴─────────────────────────────────┘");

            // Теоретическое описание ошибок
            Console.WriteLine("\n📖 ТЕОРИЯ: Типичные ошибки LINQ при преобразовании строк в числа");
            Console.WriteLine("┌────────────────────────────────────────────────────────────────────────────────────────────────┐");
            Console.WriteLine("│ 1. FormatException    - Возникает, когда строка имеет неверный формат для преобразования      │");
            Console.WriteLine("│ 2. OverflowException  - Возникает, когда число выходит за пределы диапазона int               │");
            Console.WriteLine("│ 3. ArgumentNullException - Возникает, если входная строка равна null                          │");
            Console.WriteLine("└────────────────────────────────────────────────────────────────────────────────────────────────┘");
        }

        /// <summary>
        /// Задание 2: PLINQ для подсчета суммы с обработкой ошибок
        /// </summary>
        static void PlinqDivisionSumCalculation()
        {
            Console.WriteLine("\n📌 ЗАДАНИЕ 2: PLINQ запрос для подсчета суммы S = Σ(элемент / x)");
            Console.WriteLine(new string('─', 80));
            Console.WriteLine("Условие: Каждый элемент целочисленного массива делится на x,");
            Console.WriteLine("где x = последняя цифра порядкового номера элемента в массиве");
            Console.WriteLine("Порядковый номер = индекс + 1\n");

            // Генерация тестового массива
            int[] array = Enumerable.Range(1, 25).ToArray();

            Console.WriteLine("📊 Исходный массив чисел (25 элементов):");
            Console.WriteLine($"[{string.Join(", ", array)}]");

            // Вывод информации о делителях
            Console.WriteLine("\n📐 Таблица делителей x (последняя цифра порядкового номера):");
            Console.WriteLine("┌────────────┬──────────────┬────────────────────────────────────────────────┐");
            Console.WriteLine("│ Индекс     │ Порядковый № │ x (последняя цифра)                            │");
            Console.WriteLine("├────────────┼──────────────┼────────────────────────────────────────────────┤");

            for (int i = 0; i < Math.Min(20, array.Length); i++)
            {
                int orderNum = i + 1;
                int x = orderNum % 10;
                string note = x == 0 ? " (деление на ноль → заменяем на 1)" : "";
                Console.WriteLine($"│ {i,6}     │ {orderNum,8}      │ {x}{note,-46} │");
            }
            if (array.Length > 20)
                Console.WriteLine($"│ ...        │ ...          │ ...                                            │");
            Console.WriteLine("└────────────┴──────────────┴────────────────────────────────────────────────┘");

            Console.WriteLine("\n" + new string('─', 80));
            Console.WriteLine("🔹 ВЫПОЛНЕНИЕ PLINQ ЗАПРОСА");
            Console.WriteLine("Опции PLINQ: WithDegreeOfParallelism, WithExecutionMode, WithCancellation\n");

            Stopwatch sw = Stopwatch.StartNew();

            double sum = 0;
            int successCount = 0;
            int errorCount = 0;
            var errorDetails = new ConcurrentBag<(int Index, string ErrorType, string Message)>();

            try
            {
                // Создаем CancellationTokenSource для демонстрации отмены (не используем в этом запуске)
                using var cts = new CancellationTokenSource();

                // PLINQ запрос
                var results = array
                    .AsParallel()
                    .WithDegreeOfParallelism(Environment.ProcessorCount)
                    .WithExecutionMode(ParallelExecutionMode.ForceParallelism)
                    .WithMergeOptions(ParallelMergeOptions.AutoBuffered)
                    .Select((value, index) =>
                    {
                        try
                        {
                            // Определяем x = последняя цифра порядкового номера
                            int orderNumber = index + 1;
                            int x = orderNumber % 10;

                            // Обработка деления на ноль
                            if (x == 0)
                            {
                                // Демонстрация обработки - заменяем на 1
                                return new
                                {
                                    Index = index,
                                    Value = value,
                                    X = 1,  // Заменяем на 1
                                    OriginalX = 0,
                                    Result = (double)value / 1,
                                    IsError = false,
                                    Warning = "Деление на ноль → использовано x=1",
                                    ErrorType = (string)null
                                };
                            }

                            double result = (double)value / x;

                            return new
                            {
                                Index = index,
                                Value = value,
                                X = x,
                                OriginalX = x,
                                Result = result,
                                IsError = false,
                                Warning = (string)null,
                                ErrorType = (string)null
                            };
                        }
                        catch (DivideByZeroException ex)
                        {
                            errorDetails.Add((index, "DivideByZeroException", ex.Message));
                            return new
                            {
                                Index = index,
                                Value = value,
                                X = 0,
                                OriginalX = 0,
                                Result = 0.0,
                                IsError = true,
                                Warning = (string)null,
                                ErrorType = "DivideByZeroException"
                            };
                        }
                        catch (Exception ex)
                        {
                            errorDetails.Add((index, "GeneralException", ex.Message));
                            return new
                            {
                                Index = index,
                                Value = value,
                                X = 0,
                                OriginalX = 0,
                                Result = 0.0,
                                IsError = true,
                                Warning = (string)null,
                                ErrorType = "Exception"
                            };
                        }
                    })
                    .OrderBy(x => x.Index)  // Сохраняем порядок для читаемости
                    .ToList();

                sw.Stop();

                // Вывод результатов
                Console.WriteLine("┌───────┬──────────┬─────┬──────────────┬────────────┬─────────────────────────────────┐");
                Console.WriteLine("│ Индекс│ Элемент  │ x   │ Результат    │ Статус     │ Примечание                       │");
                Console.WriteLine("├───────┼──────────┼─────┼──────────────┼────────────┼─────────────────────────────────┤");

                foreach (var item in results)
                {
                    string status = item.IsError ? "❌ ОШИБКА" : "✅ OK";
                    string note = "";

                    if (!item.IsError && item.Warning != null)
                        note = item.Warning;
                    else if (item.IsError)
                        note = $"Ошибка: {item.ErrorType}";

                    Console.WriteLine($"│ {item.Index,5} │ {item.Value,8} │ {item.X,3} │ {item.Result,12:F4} │ {status,-10} │ {note,-31} │");

                    if (!item.IsError)
                    {
                        sum += item.Result;
                        successCount++;
                    }
                    else
                    {
                        errorCount++;
                    }
                }
                Console.WriteLine("└───────┴──────────┴─────┴──────────────┴────────────┴─────────────────────────────────┘");

                // Вывод статистики
                Console.WriteLine("\n" + new string('─', 80));
                Console.WriteLine("📊 РЕЗУЛЬТАТЫ PLINQ ОБРАБОТКИ");
                Console.WriteLine($"┌────────────────────────────────────────────────────────────────────────────────┐");
                Console.WriteLine($"│ ✅ Успешно обработано элементов:      {successCount,3} из {array.Length,-3}                     │");
                Console.WriteLine($"│ ❌ Ошибок при обработке:              {errorCount,3}                                      │");
                Console.WriteLine($"│ 📈 Общая сумма S = Σ(элемент / x):    {sum,10:F6}                               │");
                Console.WriteLine($"│ ⏱️  Время выполнения:                 {sw.ElapsedMilliseconds,4} мс                                │");
                Console.WriteLine($"│ 🖥️  Количество используемых потоков:  {Environment.ProcessorCount,3}                                      │");
                Console.WriteLine($"└────────────────────────────────────────────────────────────────────────────────┘");

                // Дополнительная информация
                Console.WriteLine($"\n📐 Проверка вычислений (первые 5 элементов):");
                for (int i = 0; i < Math.Min(5, array.Length); i++)
                {
                    int orderNum = i + 1;
                    int x = orderNum % 10;
                    if (x == 0) x = 1;
                    double expected = (double)array[i] / x;
                    Console.WriteLine($"   Элемент[{i}] = {array[i]}, порядковый №{orderNum}, x={x}, вклад в сумму = {expected:F4}");
                }
            }
            catch (AggregateException aggEx)
            {
                sw.Stop();
                Console.WriteLine("\n❌ ПЕРЕХВАТ AGGREGATEEXCEPTION (Parallel Exception)");
                Console.WriteLine($"   Сообщение: {aggEx.Message}");
                Console.WriteLine($"   Количество внутренних исключений: {aggEx.InnerExceptions.Count}");
                Console.WriteLine("\n   Внутренние исключения:");

                int exCount = 1;
                foreach (var innerEx in aggEx.InnerExceptions)
                {
                    Console.WriteLine($"   {exCount++}. {innerEx.GetType().Name}: {innerEx.Message}");
                }
            }
            catch (OperationCanceledException)
            {
                sw.Stop();
                Console.WriteLine("\n❌ ОПЕРАЦИЯ ОТМЕНЕНА: OperationCanceledException");
                Console.WriteLine("   Запрос был отменен через CancellationToken");
            }
            catch (OutOfMemoryException)
            {
                sw.Stop();
                Console.WriteLine("\n❌ ОШИБКА ПАМЯТИ: OutOfMemoryException");
                Console.WriteLine("   Слишком большой объем данных для параллельной обработки");
            }
            catch (Exception ex)
            {
                sw.Stop();
                Console.WriteLine($"\n❌ НЕОБРАБОТАННОЕ ИСКЛЮЧЕНИЕ: {ex.GetType().Name}");
                Console.WriteLine($"   Сообщение: {ex.Message}");
            }

            // Теоретическое описание PLINQ ошибок
            Console.WriteLine("\n" + new string('─', 80));
            Console.WriteLine("📖 ТЕОРИЯ: Специфические ошибки PLINQ");
            Console.WriteLine("┌────────────────────────────────────────────────────────────────────────────────────────────────┐");
            Console.WriteLine("│ 1. AggregateException    - Одно или несколько исключений в параллельных потоках               │");
            Console.WriteLine("│ 2. OperationCanceledException - Отмена операции через CancellationToken                       │");
            Console.WriteLine("│ 3. OutOfMemoryException   - Чрезмерное разбиение данных или нехватка памяти                   │");
            Console.WriteLine("│ 4. InvalidOperationException - Некорректное использование PLINQ операций                     │");
            Console.WriteLine("└────────────────────────────────────────────────────────────────────────────────────────────────┘");
        }
    }

    /// <summary>
    /// Extension методы для демонстрации
    /// </summary>
    public static class Extensions
    {
        public static int SafeParseToInt(this string value, int defaultValue = 0)
        {
            if (int.TryParse(value, out int result))
                return result;
            return defaultValue;
        }

        public static bool IsValidNumber(this string value)
        {
            return int.TryParse(value, out _);
        }
    }
}