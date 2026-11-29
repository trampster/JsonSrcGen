```

BenchmarkDotNet v0.15.8, Windows 11 (10.0.26200.9974/25H2/2025Update/HudsonValley2)
13th Gen Intel Core i9-13905H 2.60GHz, 1 CPU, 20 logical and 14 physical cores
.NET SDK 11.0.100
  [Host]    : .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v3
  MediumRun : .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v3

Job=MediumRun  IterationCount=15  LaunchCount=2
WarmupCount=10

```
| Method                                 | Payload         | ContentLength | Mean       | Error      | StdDev     | Median     | Gen0    | Gen1   | Allocated |
|--------------------------------------- |---------------- |-------------- |-----------:|-----------:|-----------:|-----------:|--------:|-------:|----------:|
| **Hand_StreamToContentLengthPooledBuffer** | **Small_1Item**     | **False**         |   **1.141 μs** |  **0.2424 μs** |  **0.3553 μs** |   **1.029 μs** |  **0.0610** |      **-** |     **776 B** |
| **Hand_StreamToContentLengthPooledBuffer** | **Small_1Item**     | **True**          |   **1.107 μs** |  **0.1972 μs** |  **0.2890 μs** |   **1.162 μs** |  **0.0610** |      **-** |     **776 B** |
| **Hand_StreamToContentLengthPooledBuffer** | **Large_1000Items** | **False**         | **265.171 μs** | **49.6458 μs** | **72.7702 μs** | **216.472 μs** | **11.4746** | **4.1504** |  **145248 B** |
| **Hand_StreamToContentLengthPooledBuffer** | **Large_1000Items** | **True**          | **338.718 μs** | **39.9796 μs** | **59.8397 μs** | **357.382 μs** | **11.2305** | **3.9063** |  **145248 B** |
