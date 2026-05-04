namespace DeadLock;

public class Primitives
{
    public static void RunWithError()
    {
        int i = 0;
        for (int j = 0; j < 10000; j++)
        {
            Task.Run(() =>
            {
                i = i + 1;
            });
        }

        Thread.Sleep(1000);
        Console.WriteLine("With error: {0}", i);
    }

    public static void RunWitMonitor()
    {
        object o = new object();
        int i = 0;

        for (int j = 0; j < 10000; j++)
        {
            Task.Run(() =>
            {
                try
                {
                    Monitor.Enter(o);
                    i++;
                }
                finally
                {
                    Monitor.Exit(o);
                }
            });
        }

        Thread.Sleep(1000);
        Console.WriteLine("With monitor: {0}", i);
    }

    public static void RunWithLock()
    {
        object o = new object();
        int i = 0;

        for (int j = 0; j < 10000; j++)
        {
            Task.Run(() =>
            {
                lock (o)
                {
                    i = i + 1;
                }
            });
        }

        Thread.Sleep(1000);
        Console.WriteLine("With lock: {0}", i);
    }

    public static void RunWithSemaphore()
    {
        var semaphore = new SemaphoreSlim(1);
        int i = 0;

        for (int j = 0; j < 10000; j++)
        {
            Task.Run(() =>
            {
                try
                {
                    semaphore.Wait();
                    i++;
                }
                finally
                {
                    semaphore.Release();
                }
            });
        }

        Thread.Sleep(1000);
        Console.WriteLine("With semaphore: {0}", i);
    }

    public static void RunWithMutex()
    {
        Mutex mutex = new Mutex(); // может быть именованный
        int i = 0;

        for (int j = 0; j < 10000; j++)
        {
            Task.Run(() =>
            {
                mutex.WaitOne();
                i++;
                mutex.ReleaseMutex();
            });
        }

        Thread.Sleep(1000);
        mutex.Close(); // disposable
        Console.WriteLine("With mutex: {0}", i);
    }

    public static void RunWithInterlocked()
    {
        int i = 0;

        for (int j = 0; j < 10000; j++)
        {
            Task.Run(() =>
            {
                Interlocked.Increment(ref i);
            });
        }

        Thread.Sleep(1000);
        Console.WriteLine("With Interlocked.Increment: {0}", i);
    }
}