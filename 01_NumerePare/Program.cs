Console.Write("n = ");
int n = int.Parse(Console.ReadLine()!);
int evenCount = 0;

for (int i = 0; i < n; i++)
{
    Console.Write($"Numarul {i + 1}: ");
    long number = long.Parse(Console.ReadLine()!);
    if (number % 2 == 0)
    {
        evenCount++;
    }
}

Console.WriteLine($"Numere pare: {evenCount}");
