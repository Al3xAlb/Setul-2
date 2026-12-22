Console.Write("n = ");
int n = int.Parse(Console.ReadLine()!);
bool nondecreasing = true;
bool nonincreasing = true;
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
            nondecreasing = false;
        }

        if (current > previous)
        {
            nonincreasing = false;
        }
    }

    previous = current;
    hasPrevious = true;
}

Console.WriteLine(nondecreasing || nonincreasing
    ? "Secventa este monotona."
    : "Secventa nu este monotona.");
