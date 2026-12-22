Console.Write("n = ");
int n = int.Parse(Console.ReadLine()!);
bool decreasing = false;
bool bitonic = true;
bool hasPrevious = false;
long previous = 0;

for (int i = 0; i < n; i++)
{
    Console.Write($"Numarul {i + 1}: ");
    long current = long.Parse(Console.ReadLine()!);

    if (hasPrevious)
    {
        if (current < previous)
        {
            decreasing = true;
        }
        else if (current > previous && decreasing)
        {
            bitonic = false;
        }
    }

    previous = current;
    hasPrevious = true;
}

Console.WriteLine(bitonic
    ? "Secventa este bitonica."
    : "Secventa nu este bitonica.");
