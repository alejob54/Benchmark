// See https://aka.ms/new-console-template for more information
using Benchmark;

Console.WriteLine("Starting ...");

//new ProcessorBenchmark(Environment.ProcessorCount, int.MaxValue).RunCpuIntensiveBenchmark();

ParallelTests.Main();

Console.WriteLine("Ending ...");