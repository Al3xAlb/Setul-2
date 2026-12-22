Console.Write("n = ");
int n = int.Parse(Console.ReadLine()!);
bool increasing = true;
bool hasPrevious = false;
long previous = 0;

for (int i = 0; i < n; i++)
{
    Console.Write($"Numarul {i + 1}: ");
    long current = long.Parse(Console.ReadLine()!);
    if (hasPrevious && current < previous)
    {
        increasing = false;
    }

    previous = current;
    hasPrevious = true;
}

Console.WriteLine(increasing
    ? "Secventa este in ordine crescatoare."
    : "Secventa nu este in ordine crescatoare.");
