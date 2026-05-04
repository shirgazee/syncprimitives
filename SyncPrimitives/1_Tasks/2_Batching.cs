using System.Collections.Concurrent;

namespace DeadLock;

/*
 * Задача
 * Есть некоторый сервис, который одновременно способен обработать максимум N запросов.
 * Например, отдать по id некоторую информацию. У него есть только метод Get(int id),
 * метода получения по нескольким id нет.
 * Необходимо реализовать клиент, который будет получать информацию по нескольким id (которых может быть больше N).
 */

public class Response
{
    // какие-то данные по id
}

public interface IClient
{
    // не более N запросов одновременно
    Task<Response> GetAsync(long id);
}

public class Client : IClient
{
    public async Task<Response> GetAsync(long id)
    {
        return new Response();
    }
}

public static class Batching
{
    public static Task<Response[]> GetArrayAsync(this IClient client, long[] ids, int maxDegreeOfParallelism)
    {
        // Реализовать
        return null!;
    }

    #region Решение

    #region Решение в лоб

    public static async Task<Response[]> HeadOnApproachGetArrayAsync(this IClient client, long[] ids,
        int maxDegreeOfParallelism)
    {
        var responses = new ConcurrentBag<Response>();
        var currentPosition = 0;

        while (currentPosition < ids.Length)
        {
            var batch = new List<Task>();
            for (int i = 0; i < maxDegreeOfParallelism; i++)
            {
                if (currentPosition == ids.Length)
                    break;

                var id = ids[currentPosition];
                var task = Task.Run(async () =>
                {
                    var response = await client.GetAsync(id);
                    responses.Add(response);
                });
                batch.Add(task);
                currentPosition++;
            }

            await Task.WhenAll(batch);
        }

        return responses.ToArray();
    }

    #endregion

    #region Решение через батчи (в linq они называются Chunks)

    public static async Task<Response[]> ChunkApproachGetArrayAsync(this IClient client, long[] ids,
        int maxDegreeOfParallelism)
    {
        var results = new ConcurrentBag<Response>();
        var chunks = ids.Chunk(maxDegreeOfParallelism);

        foreach (var chunk in chunks)
        {
            var tasks = new List<Task>();
            foreach (var id in chunk)
            {
                var task = Task.Run(async () =>
                {
                    var result = await client.GetAsync(id);
                    results.Add(result);
                });
                tasks.Add(task);
            }

            await Task.WhenAll(tasks);
        }

        return results.ToArray();
    }

    #endregion

    #region Решение на семафоре

    public static async Task<Response[]> SemaphoreSlimGetArrayAsync(this IClient client, long[] ids,
        int maxDegreeOfParallelism)
    {
        var responses = new ConcurrentBag<Response>();
        var semaphore = new SemaphoreSlim(maxDegreeOfParallelism);
        // Параметр initialCount указывает, сколько запросов может быть обработано параллельно

        async Task ProcessId(long id)
        {
            await semaphore.WaitAsync();
            try
            {
                var response = await client.GetAsync(id);
                responses.Add(response);
            }
            finally
            {
                semaphore.Release();
            }
        }

        var tasks = new List<Task>();
        foreach (var id in ids)
        {
            tasks.Add(ProcessId(id));
        }

        await Task.WhenAll(tasks);

        return responses.ToArray();
    }

    #endregion

    #region Решение через Parallel.ForEachAsync

    public static async Task<Response[]> ParallelForEachGetArrayAsync(this IClient client, long[] ids,
        int maxDegreeOfParallelism)
    {
        var responses = new ConcurrentBag<Response>();
        var parallelOptions = new ParallelOptions { MaxDegreeOfParallelism = maxDegreeOfParallelism };

        await Parallel.ForEachAsync(
            ids,
            parallelOptions,
            async (id, cancellationToken) =>
            {
                var response = await client.GetAsync(id);
                responses.Add(response);
            });

        return responses.ToArray();
    }

    #endregion

    #endregion
}