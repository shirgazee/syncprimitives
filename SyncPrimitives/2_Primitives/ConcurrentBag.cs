using System.Collections.Concurrent;

namespace DeadLock;

public class ConcurrentBag
{
    public static void RunWithList()
    {
        List<int> values = new List<int>();
        var tasks = new List<Task>();

        for (int j = 0; j < 1000; j++)
        {
            tasks.Add(
                Task.Run(() =>
                {
                    int i = Random.Shared.Next(0, 1000);
                    values.Add(i);
                }));
        }

        Task.WaitAll(tasks.ToArray());
        Console.WriteLine("With list: {0}", values.Count);
    }

    public static void RunWithConcurrentBag()
    {
        ConcurrentBag<int> values = new ConcurrentBag<int>();

        for (int j = 0; j < 1000; j++)
        {
            Task.Run(() =>
            {
                int i = Random.Shared.Next(0, 1000);
                values.Add(i);
            });
        }

        Thread.Sleep(1000);
        Console.WriteLine("With concurrent bag: {0}", values.Count);
    }

    public static void RunWithBothListAndConcurrentBag()
    {
        ConcurrentBag<int> concurrentBag = new ConcurrentBag<int>();
        List<int> list = new List<int>();

        for (int j = 0; j < 10000; j++)
        {
            Task.Run(() =>
            {
                int i = Random.Shared.Next(0, 1000000);
                concurrentBag.Add(i);
                list.Add(i);
            });
        }

        Thread.Sleep(1000);
        foreach (var listValue in list)
        {
            if (!concurrentBag.Contains(listValue))
                Console.WriteLine($"This variable is not found in concurrent bag: {listValue}");
        }

        Console.WriteLine("With concurrent bag: {0}", concurrentBag.Count);
        Console.WriteLine("With concurrent bag: {0}", list.Count);
    }
}