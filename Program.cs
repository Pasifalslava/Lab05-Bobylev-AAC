// // using System.Diagnostics;

// // const int size = 50_000_000;
// // int[] data = new int[size];
// // for (int i = 0; i < data.Length; i++)
// // {
// //     data[i] = i;
// // }

// // long sum = 0;
// // Stopwatch timer = Stopwatch.StartNew();
// // for (int i = 0; i < data.Length; i++)
// // {
// //     sum += data[i];
// // }
// // timer.Stop();
// // Console.WriteLine($"Результат (шаг 1): {sum}");
// // Console.WriteLine($"Время (шаг 1): {timer.ElapsedMilliseconds} мс");

// // long sumStep16 = 0;
// // Stopwatch timer16 = Stopwatch.StartNew();
// // for (int i = 0; i < data.Length; i += 16)
// // {
// //     sumStep16 += data[i];
// // }
// // timer16.Stop();
// // Console.WriteLine($"Результат (шаг 16): {sumStep16}");
// // Console.WriteLine($"Время (шаг 16): {timer16.ElapsedMilliseconds} мс");

// using System.Diagnostics;

// const int size = 50_000_000;
// const int repetitions = 5;
// int[] data = new int[size];
// for (int i = 0; i < data.Length; i++)
// {
//     data[i] = i;
// }

// long sum = 0;
// Stopwatch timer = Stopwatch.StartNew();
// for (int r = 0; r < repetitions; r++)
// {
//     for (int i = 0; i < data.Length; i++)
//     {
//         sum += data[i];
//     }
// }
// timer.Stop();
// Console.WriteLine("Последовательный доступ (5 повторов)");
// Console.WriteLine($"Результат: {sum}");
// Console.WriteLine($"Время: {timer.ElapsedMilliseconds} мс\n");

// long sum16 = 0;
// Stopwatch timer16 = Stopwatch.StartNew();
// for (int r = 0; r < repetitions; r++)
// {
//     for (int i = 0; i < data.Length; i += 16)
//     {
//         sum16 += data[i];
//     }
// }
// timer16.Stop();
// Console.WriteLine("Доступ с шагом 16 (5 повторов)");
// Console.WriteLine($"Результат: {sum16}");
// Console.WriteLine($"Время: {timer16.ElapsedMilliseconds} мс");
using System.Diagnostics;

const int size = 50_000_000;
const int accesses = 50_000_000;
int[] data = new int[size];
for (int i = 0; i < data.Length; i++)
{
    data[i] = i;
}

int[] steps = { 1, 2, 4, 8, 16, 32, 64 };
foreach (int step in steps)
{
    RunTest($"Шаг {step}", data, step, accesses);
}

static void RunTest(string name, int[] data, int step, int accesses)
{
    long sum = 0;
    Stopwatch timer = Stopwatch.StartNew();
    int index = 0;
    for (int i = 0; i < accesses; i++)
    {
        sum += data[index];
        index += step;
        if (index >= data.Length)
        {
            index -= data.Length;
        }
    }
    timer.Stop();
    Console.WriteLine($"{name}: {timer.ElapsedMilliseconds} мс");
    Console.WriteLine($"Сумма: {sum}");
    Console.WriteLine();
}
