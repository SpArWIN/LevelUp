namespace AsyncDemoApp;

/// <summary>
/// Класс для демонстрации параллелизма.
/// </summary>
public sealed class AsyncParallelExamples
{
    /// <summary>
    /// Продемонстрировать.
    /// </summary>
    public async Task DemoAsync()
    {
        Console.WriteLine("Паралельное выполнение задач, Task.WhenAll и Task.WhenAny");
        await DemoWhenAllAsync();
        await DemoWhenAnyAsync();
        Console.WriteLine();
    }


    private async Task DemoWhenAllAsync()
    {
        Console.WriteLine("Запускаем три задачи");
        var tasks = new[]
        {
            SimulateWorkAsync("Загрузка данных с БД", 3), SimulateWorkAsync("Обработка образов", 10), SimulateWorkAsync("Отправка Email", 2)
        };
        var startTime = DateTime.Now;
        var results = await Task.WhenAll(tasks);
        var elapsedTime = DateTime.Now - startTime;
        Console.WriteLine($"\n Все задачи завершены за {elapsedTime.TotalSeconds :F1} сек");

        foreach (var result  in results)
        {
            Console.WriteLine($"Выполнен , {result}");
        }
    }

    private async Task DemoWhenAnyAsync()
    {
        Console.WriteLine("Запускаем три задачи, обрабатывая первую завершенную.");

        var tasks = new[]
        {
            SimulateWorkAsync("Медленно", 12),
            SimulateWorkAsync("Средне", 5),
            SimulateWorkAsync("Email", 2)
        };
        var completeTask = await Task.WhenAny(tasks);
        var result = await completeTask;
        Console.WriteLine($"\n Первая  завершенная задача: {result}");

        for (int i = 0; i < tasks.Length; i++)
        {
            if (tasks[i] == completeTask)
            {
                continue;
            }
            if (tasks[i].IsCompleted)
            {
                Console.WriteLine($"Задача {i +1} уже завершена : {await tasks[i]}");
            }
            else
            {
                Console.WriteLine($"Задача {i +1 } ещё в процессе..");
            }
        }
    }

    private async Task<string> SimulateWorkAsync(string operation, int seconds)
    {
        Console.WriteLine($" -> Начало {operation} ({seconds} сек.)");

        await Task.Delay(TimeSpan.FromSeconds(seconds));
        return $"{operation} выполнена за {seconds} сек.";
    }

}
