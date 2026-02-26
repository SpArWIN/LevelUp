namespace AsyncDemoApp;

/// <summary>
/// Отмена задач.
/// </summary>
public sealed class CancellationExample
{
    /// <summary>
    /// Продемонстрировать отмену.
    /// </summary>
    public async Task DemoCancellAsync()
    {
        Console.WriteLine($"\n Отмена задач");
        await DemoManualCancellationAsync();
        await DemoTimeOutCancellationAsync();
        await DemoLinkedCancellationAsync();
    }

    private async Task DemoManualCancellationAsync()
    {
        Console.WriteLine("\n  Ручная отмена по нажатию клавиши");

        using var cts = new CancellationTokenSource();
        var task = LongRunningProcessingAsync("Процесс 1", cts.Token);
        Console.WriteLine("Процесс запущен, нажмите 'C' для отмены..");

        await Task.Run(() =>
        {
            if (Console.ReadKey(true).Key != ConsoleKey.C) return;
            cts.Cancel();
            Console.WriteLine("Команда отмены получена");
        }, cts.Token);

        try
        {
            await task;
            Console.WriteLine("Проесс завершен");
        }
        catch (OperationCanceledException)
        {
            Console.WriteLine("Процесс был отменен пользователем");
        }
    }


    private async Task DemoTimeOutCancellationAsync()
    {
        Console.WriteLine("\n Отлетаем по таймауту, пример");
        using var cts = new CancellationTokenSource(TimeSpan.FromSeconds(3));
        try
        {
            await LongRunningProcessingAsync("Процессс 2", cts.Token);
            Console.WriteLine("Процесс завершен");
        }
        catch (OperationCanceledException)
        {
            Console.WriteLine("Отмена по TimeOut, 3 секунды");
        }
    }

    private async Task DemoLinkedCancellationAsync()
    {
        Console.WriteLine("\n Связанные токены отмены");
        using var cts1 = new CancellationTokenSource();
        using var cts2 = new CancellationTokenSource();
        using var linkedCts = CancellationTokenSource.CreateLinkedTokenSource(cts1.Token, cts2.Token, cts2.Token);
        var task = LongRunningProcessingAsync("Процесс 3", linkedCts.Token);
        cts2.CancelAfter(TimeSpan.FromSeconds(2));
        try
        {
            await task;
            Console.WriteLine($"Процесс успешно завершен");
        }
        catch (OperationCanceledException)
        {
            Console.WriteLine($"Процесс отменен через связанный токен");
        }
    }
    private async Task LongRunningProcessingAsync(string name, CancellationToken token)
    {
        Console.WriteLine($" Процесс запущен {name}");

        for (int i = 0; i <10; i++)
        {
            token.ThrowIfCancellationRequested();
            Console.WriteLine($"{name} шаг {i}/10");
            await Task.Delay(1000, token);
        }
        Console.WriteLine($"{name} все шаги выполнил");
    }
}
