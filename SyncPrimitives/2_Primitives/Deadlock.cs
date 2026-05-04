namespace DeadLock;

public class Deadlock
{
    public static void MakeOne()
    {
        object o1 = new object();
        object o2 = new object();

        Task.Run(() =>
        {
            lock (o1)
            {
                Thread.Sleep(1000);

                lock (o2) ; // Взаимоблокировка
            }
        });

        Console.WriteLine("Before deadlock");

        lock (o2)
        {
            Thread.Sleep(1000);

            lock (o1); // Взаимоблокировка
        }
        
        Console.WriteLine("This will never be printed");
    }
}