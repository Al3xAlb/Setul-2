Console.Write("n = ");
int n = int.Parse(Console.ReadLine()!);

if (n <= 0)
{
    Console.WriteLine("Numarul maxim de elemente consecutive egale este 0.");
    return;
}

Console.Write("Numarul 1: ");
long previous = long.Parse(Console.ReadLine()!);
int currentRun = 1;
int maximumRun = 1;

for (int i = 1; i < n; i++)
{
    Console.Write($"Numarul {i + 1}: ");
    long current = long.Parse(Console.ReadLine()!);

    if (current == previous)
    {
        currentRun++;
    }
    else
    {
        currentRun = 1;
    }

    if (currentRun > maximumRun)
    {
        maximumRun = currentRun;
    }

    previous = current;
}

Console.WriteLine($"Numarul maxim de elemente consecutive egale este {maximumRun}.");
