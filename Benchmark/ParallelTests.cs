using System;
using System.Diagnostics;

namespace Benchmark;

public static class ParallelTests
{
    private const int RangeStart = 2;
    private const int RangeEnd = 500_000_000;

    public static void Main()
    {
        Console.WriteLine("Benchmarking prime counting...");

        // Single-threaded
        var sw = Stopwatch.StartNew();
        int singleCount = CountPrimesSequential(RangeStart, RangeEnd);
        sw.Stop();
        Console.WriteLine($"[1 Thread] Primes: {singleCount}, Time: {sw.ElapsedMilliseconds} ms");

        // Multi-threaded
        sw.Restart();
        int parallelCount = CountPrimesParallel(RangeStart, RangeEnd);
        sw.Stop();
        Console.WriteLine($"[Multi Thread] Primes: {parallelCount}, Time: {sw.ElapsedMilliseconds} ms");
    }

    static int CountPrimesSequential(int start, int end)
    {
        int count = 0;
        for (int i = start; i <= end; i++)
        {
            if (IsPrime(i))
                count++;
        }
        return count;
    }

    static int CountPrimesParallel(int start, int end)
    {
        int count = 0;
        object lockObj = new object();

        Parallel.For(start, end + 1, () => 0, (i, loop, localCount) =>
        {
            if (IsPrime(i))
                localCount++;
            return localCount;
        },
        localFinalCount =>
        {
            lock (lockObj)
            {
                count += localFinalCount;
            }
        });

        return count;
    }

    static bool IsPrime(int n)
    {
        if (n < 2) return false;
        if (n == 2 || n == 3) return true;
        if (n % 2 == 0 || n % 3 == 0) return false;

        int limit = (int)Math.Sqrt(n);
        for (int i = 5; i <= limit; i += 6)
        {
            if (n % i == 0 || n % (i + 2) == 0)
                return false;
        }

        return true;
    }
}
