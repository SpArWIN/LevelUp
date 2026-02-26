namespace AsyncDemoApp;

/// <summary>
/// Асинхронные стримы.
/// </summary>
public sealed class AsyncStreamsExample
{
    /// <summary>
    /// Продемонстрировать работу стримов.
    /// </summary>
    public async Task DemoAsyncStreams()
    {
        await DemoBasicAsyncStreams();
        await DemoStreamWithFilter();
        await DemoLoadPages();
    }

    private async Task DemoBasicAsyncStreams()
    {
        Console.WriteLine("\n Базовых асинхронный стрим");
        Console.WriteLine("Генерация чисел с зарежкой : ");

        await foreach (var number in GenerateNumbersAsync(5))
        {
            Console.WriteLine($"Получено число : {number}" );
        }
    }

    private async Task DemoStreamWithFilter()
    {
        Console.WriteLine("\n Асинхронный стрим с фильтром");
        Console.WriteLine("Только чётные числа : ");
        await foreach (var number in GenerateNumbersAsync(5))
        {
            if (number % 2 == 0)
            {
                Console.WriteLine($"Чётное чило: {number}" );
            }
        }
    }

    private async Task DemoLoadPages()
    {
        Console.WriteLine($"Пример загрузки данных");
        await foreach (var number in GenerateDataPagesAsync())
        {
            Console.WriteLine($" Обработана страница {number.PageNumber} ");
        }
    }

    private async IAsyncEnumerable<int> GenerateNumbersAsync(int count)
    {
        for (int i = 0; i < count; i++)
        {
            await Task.Delay(500);
            yield return i;
        }
    }

    private async IAsyncEnumerable<DataPage> GenerateDataPagesAsync()
    {
        var pages = new[]
        {
            new DataPage(1, new[]
            {
                "Товар А", "Товар Б"
            }),
            new DataPage(2, new[]
            {
                "Товар С", "Товар Д",
            })
        };

        foreach (var page in pages)
        {
           await Task.Delay(700);
           yield return page;
        }
    }

    private record DataPage(int PageNumber , string[] Items);

}
