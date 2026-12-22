Console.Write("n = ");
int n = int.Parse(Console.ReadLine()!);
int negativeCount = 0;
int zeroCount = 0;
int positiveCount = 0;

for (int i = 0; i < n; i++)
{
    Console.Write($"Numarul {i + 1}: ");
    long number = long.Parse(Console.ReadLine()!);

    if (number < 0)
    {
        negativeCount++;
    }
    else if (number == 0)
    {
        zeroCount++;
    }
    else
    {
        positiveCount++;
    }
}

Console.WriteLine($"Negative: {negativeCount}");
Console.WriteLine($"Zero: {zeroCount}");
Console.WriteLine($"Pozitive: {positiveCount}");
