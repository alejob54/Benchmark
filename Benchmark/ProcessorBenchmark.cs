using System;
using System.Diagnostics;
using System.Threading;
using System.Threading.Tasks;

namespace Benchmark
{
    public class ProcessorBenchmark
    {
        private int _numThreads;
        private int _iterations;

        public ProcessorBenchmark(int numThreads, int iterations)
        {
            _numThreads = numThreads;
            _iterations = iterations;
        }

        public void RunAllBenchmarks()
        {
            Console.WriteLine($"Running benchmarks with {_numThreads} threads and {_iterations} iterations per task...");
            RunCpuIntensiveBenchmark();
            RunMemoryIntensiveBenchmark();
            RunIOIntensiveBenchmark();
        }

        public void RunCpuIntensiveBenchmark()
        {
            Console.WriteLine("Starting CPU Intensive Benchmark...");
            var tasks = new Task[_numThreads];

            var stopwatch = Stopwatch.StartNew();

            for (int i = 0; i < _numThreads; i++)
            {
                tasks[i] = Task.Run(() =>
                {
                    double result = 0;
                    for (int j = 0; j < _iterations; j++)
                    {
                        result += Math.Sqrt(j) * Math.Sin(j);
                        result += Math.Cos(j) * Math.Sin(j);
                    }
                });
            }

            Task.WaitAll(tasks);
            stopwatch.Stop();

            Console.WriteLine($"CPU Benchmark completed in {stopwatch.Elapsed.TotalMilliseconds} ms");
        }

        public void RunMemoryIntensiveBenchmark()
        {
            Console.WriteLine("Starting Memory Intensive Benchmark...");
            var tasks = new Task[_numThreads];
            var stopwatch = Stopwatch.StartNew();
            for (int i = 0; i < _numThreads; i++)
            {
                tasks[i] = Task.Run(() =>
                {
                    for (int j = 0; j < _iterations; j++)
                    {
                        var arr = new byte[1024 * 1024]; // 1MB
                        for (int k = 0; k < arr.Length; k++)
                        {
                            arr[k] = (byte)(k % 256);
                        }
                    }
                });
            }
            Task.WaitAll(tasks);
            stopwatch.Stop();
            Console.WriteLine($"Memory Benchmark completed in {stopwatch.ElapsedMilliseconds} ms");
        }

        public void RunIOIntensiveBenchmark()
        {
            Console.WriteLine("Starting IO Intensive Benchmark...");
            var tasks = new Task[_numThreads];
            var stopwatch = Stopwatch.StartNew();
            for (int i = 0; i < _numThreads; i++)
            {
                tasks[i] = Task.Run(() =>
                {
                    string tempFile = Path.GetTempFileName();
                    for (int j = 0; j < _iterations; j++)
                    {
                        File.WriteAllText(tempFile, new string('A', 1024 * 1024)); // Write 1MB
                        var content = File.ReadAllText(tempFile);
                    }
                    File.Delete(tempFile);
                });
            }
            Task.WaitAll(tasks);
            stopwatch.Stop();
            Console.WriteLine($"IO Benchmark completed in {stopwatch.ElapsedMilliseconds} ms");
        }
    }
}
