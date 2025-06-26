using System;
using Accord.Neuro;
using Accord.Neuro.Learning;

class Program
{
    static void Main()
    {
        // Обучающая выборка: все пары целых чисел от 0 до 10
        int min = 0, max = 999;
        int count = (max - min + 1) * (max - min + 1);
        double[][] input = new double[count][];
        double[][] output = new double[count][];
        int idx = 0;
        for (int i = min; i <= max; i++)
        {
            for (int j = min; j <= max; j++)
            {
                input[idx] = new double[] { i, j };
                output[idx] = new double[] { i + j };
                idx++;
            }
        }

        // Сеть без скрытых слоёв, только LinearFunction
        var network = new ActivationNetwork(
            new RectifiedLinearFunction(),
            2,
            1
        );
        //new NguyenWidrow(network).Randomize();
        network.Randomize();

        var teacher = new BackPropagationLearning(network)
        {
            LearningRate = 1
        };

        int epoch = 0;
        double error;
        do
        {
            error = teacher.RunEpoch(input, output);
            epoch++;
           // if (epoch % 100 == 0)
                Console.WriteLine($"Эпоха {epoch}, ошибка: {error}");
        }
        while (error > 0.0001 && epoch < 10000);

        // Тестирование сети
        Console.WriteLine("Результаты после обучения:");
        for (int i = 0; i <= 10; i++)
        {
            for (int j = 0; j <= 10; j++)
            {
                var result = network.Compute(new double[] { i, j });
                Console.WriteLine($"{i} + {j} = {result[0]:F3} (ожидалось: {i + j})");
            }
        }

        Console.WriteLine("--------------------------------");
        Console.WriteLine("Для выхода нажмите ESC. Для продолжения введите два числа.");

        while (true)
        {
            Console.WriteLine("Введите первое число: ");
            string inputA = ReadLineWithEsc();
            if (inputA == null) break;

            Console.WriteLine("Введите второе число: ");
            string inputB = ReadLineWithEsc();
            if (inputB == null) break;

            if (int.TryParse(inputA, out int a) && int.TryParse(inputB, out int b))
            {
                var result = network.Compute(new double[] { a, b });
                Console.WriteLine($"{a} + {b} = {result[0]:F3}");
            }
            else
            {
                Console.WriteLine("Ошибка ввода. Пожалуйста, введите целые числа.");
            }
        }

        // Локальная функция для чтения строки с возможностью выхода по ESC
        string ReadLineWithEsc()
        {
            var input = "";
            ConsoleKeyInfo key;
            while (true)
            {
                key = Console.ReadKey(true);
                if (key.Key == ConsoleKey.Escape)
                    return null;
                if (key.Key == ConsoleKey.Enter)
                {
                    Console.WriteLine();
                    break;
                }
                if (key.Key == ConsoleKey.Backspace)
                {
                    if (input.Length > 0)
                    {
                        input = input.Substring(0, input.Length - 1);
                        Console.Write("\b \b");
                    }
                }
                else
                {
                    input += key.KeyChar;
                    Console.Write(key.KeyChar);
                }
            }
            return input;
        }
    }
} 