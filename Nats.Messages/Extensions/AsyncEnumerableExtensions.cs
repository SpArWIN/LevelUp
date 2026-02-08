namespace Nats.Messages.Extensions;

public static class AsyncEnumerableExtensions
{
    public static Task ForEachAsync<T>(this IAsyncEnumerable<T> source,
        Func<T, CancellationToken, Task> action,
        CancellationToken cancellationToken = default)
    {
       return ForEachHelper(source, action, cancellationToken);
    }
    
    private static async Task ForEachHelper<T>(
        IAsyncEnumerable<T> source, 
        Func<T, CancellationToken, Task> action, 
        CancellationToken cancellationToken)
    {
        await foreach (var item in source.WithCancellation(cancellationToken).ConfigureAwait(false))
        {
            await action(item, cancellationToken).ConfigureAwait(false);
        }
    }
}