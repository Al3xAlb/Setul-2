Console.Write("n = ");
int n = int.Parse(Console.ReadLine()!);

if (n <= 0)
{
    Console.WriteLine("Secventa nu este crescatoare rotita.");
    return;
}

Console.Write("Numarul 1: ");
long first = long.Parse(Console.ReadLine()!);
long previous = first;
int drops = 0;

for (int i = 1; i < n; i++)
{
    Console.Write($"Numarul {i + 1}: ");
    long current = long.Parse(Console.ReadLine()!);
    if (previous > current)
    {
        drops++;
    }

    previous = current;
}

if (previous > first)
{
    drops++;
}

Console.WriteLine(drops <= 1
    ? "Secventa este crescatoare rotita."
    : "Secventa nu este crescatoare rotita.");
