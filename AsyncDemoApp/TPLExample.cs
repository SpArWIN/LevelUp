using System.Collections.Concurrent;

namespace AsyncDemoApp;

/// <summary>
/// Task Parallel Library.
/// </summary>
public sealed class TPLExample
{
    /// <summary>
    /// Демонстрация TPL.
    /// </summary>
    public async Task DemoTPLAsync()
    {
        Console.WriteLine($"\n Параллельное программирование");
        await DemoParallelFor();
        await DemoParallelForEach();
        await DemoPlinq();
        await DemoConcurrentCollection();
    }

    private Task DemoParallelFor()
    {
        Console.WriteLine("\n Parallel.For");
        var result = new ConcurrentBag<string>();

        Parallel.For(0, 10, i =>
        {
            var threadId = Thread.CurrentThread.ManagedThreadId;
            var message = $"Итерация {i} выполняетя на потоке {threadId}";
            result.Add(message);
            Console.WriteLine($"{message}");
            Thread.Sleep(500);
        });
        Console.WriteLine($"Всего выполнено итераций {result.Count}");
        return Task.CompletedTask;
    }

    private Task DemoParallelForEach()
    {
        Console.WriteLine($"\n Parallel.ForEach");
        var data = Enumerable.Range(1, 8).ToList();
        var results = new ConcurrentDictionary<int, int>();
        Parallel.ForEach(data, new ParallelOptions()
        {
            MaxDegreeOfParallelism = 4
        }, item =>
        {
            var threadId = Thread.CurrentThread.ManagedThreadId;
            var result = item * item;
            results.TryAdd(item, result);
            Console.WriteLine($" Число {item}^2 = {result} (поток {threadId})");
            Thread.Sleep(500);
        });
        Console.WriteLine($"Обработка то элементов {results.Count}");
        return Task.CompletedTask;
    }

    private Task DemoPlinq()
    {
        Console.WriteLine($"\n PLINQ");
        var numbers = Enumerable.Range(1, 20);
        var results = numbers.AsParallel()
            .WithDegreeOfParallelism(3)
            .Where(n => n % 2 == 0)
            .Select(num =>
            {
                Thread.Sleep(50);
                return new
                {
                    Number = num,
                    Square = num * num
                };
            }).ToList();

        Console.WriteLine($"Четные числа  и их квадраты при параллельном вычислении:");
        foreach (var item in results.OrderBy(x=>x.Number))
        {
            Console.WriteLine($" {item.Number} -> {item.Square} ");
        }
        return Task.CompletedTask;
    }

    private Task DemoConcurrentCollection()
    {
        Console.WriteLine($"\n Конкуретные коллекции");
        var concurrentDict = new ConcurrentDictionary<int, string>();
        var concurrentBag = new ConcurrentBag<int>();

        Parallel.For(0, 10, i =>
        {
            concurrentDict.TryAdd(i, $"Значение {i}");
            concurrentBag.Add(i * 10);
            Thread.Sleep(50);
        });
        Console.WriteLine($"ConcurrentDictionary : {concurrentDict.Count} элементов");
        Console.WriteLine($"ConcurrentBag : {concurrentBag.Count} элементов");

        if (concurrentDict.TryGetValue(5, out  var  value))
        {
            Console.WriteLine($"Значение  для 5 ключа : {value}");
        }
        return Task.CompletedTask;
    }


}
