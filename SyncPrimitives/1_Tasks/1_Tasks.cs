namespace DeadLock;

public class Tasks
{
    private static void CalculateSum()
    {
        // Simulate a time-consuming operation
        Console.WriteLine("INSIDE TASK: Starting a time consuming operation");
        for (int i = 0; i < 100000; i++)
        {
            for (int j = 0; j < 100000; j++)
            {
                _ = i + j;
            }
        }
        
        Console.WriteLine("INSIDE TASK: Finished time consuming operation");
    }

    private static void InfiniteOperation()
    {
        // Simulate an infinite operation
        Console.WriteLine("INSIDE TASK: Starting an infinite operation");
        while (true)
        {
            _ = Random.Shared.Next();
        }
    }
    
    public static void RunTimeConsumingOperation()
    {
        var task = Task.Run(CalculateSum);
        Console.WriteLine("While time consuming operation is in progress...");

        task.Wait();
        
        Console.WriteLine("After time consuming operation");
    }
    
    public static void RunWhenAll()
    {
        List<Task> tasks = new List<Task>();

        // Add some tasks that perform a lengthy operation
        for (int i = 0; i < 17; i++)
        {
            tasks.Add(Task.Run(CalculateSum));
        }
        
        Task.WhenAll(tasks).GetAwaiter().GetResult();
        Console.WriteLine("After WhenAll");
    }
    
    public static void RunParallelForeach()
    {
        var range = Enumerable.Range(0, 17);
        Parallel.ForEach(range, number =>
        {
            CalculateSum();
        });
        
        Console.WriteLine("After Parallel.ForEach");
    }
    
    public static void RunCountDownEvent()
    {
        int count = 5;
        CountdownEvent ce = new CountdownEvent(count);

        // Add some tasks that perform a lengthy operation
        for (int i = 0; i < count; i++)
        {
            Task.Run(() =>
            {
                CalculateSum();
                ce.Signal();
                Console.WriteLine($"ce count: {ce.CurrentCount}");
            });
        }
        
        ce.Wait(); // блокировка
        Console.WriteLine("After countdown event");
    }

    public static void RunCancellationToken() // починить дебаг
    {
        using var cts = new CancellationTokenSource(TimeSpan.FromSeconds(5));

        try
        {
            var task = Task.Run(InfiniteOperation); // тут передача токена не даст эффекта
            task.Wait(cts.Token);
        }
        catch (OperationCanceledException e)
        {
            Console.WriteLine("System.OperationCanceledException");
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
        }
        
        Console.WriteLine("After the cancellation token trigger");
    }

    public static void RunWithException()
    {
        try
        {
            var task = Task.Run(() =>
            {
                var x = 1;
                var y = 0;
                _ = x / y;
            });
            task.Wait();
        }
        catch (DivideByZeroException)
        {
            Console.WriteLine("DivideByZeroException"); // тут не попадем
        }
        catch (AggregateException e)
        {
            Console.WriteLine(e.Message); // а тут попадем
        }
    }

    public static void RunWith2Exceptions()
    {
        var task1 = Task.Run(() => throw new InvalidOperationException("Invalid operation!"));
        var task2 = Task.Run(() => throw new DivideByZeroException("нельзя делить на 0"));

        Thread.Sleep(1000);
        var result = Task.WhenAll(task1, task2);

        Console.WriteLine(result.Exception?.Message);
        Console.WriteLine(result.Exception?.GetType().Name);
        Console.WriteLine(result.Exception?.InnerExceptions.Count);
    }
}