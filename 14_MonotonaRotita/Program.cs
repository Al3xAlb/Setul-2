Console.Write("n = ");
int n = int.Parse(Console.ReadLine()!);

if (n <= 0)
{
    Console.WriteLine("Secventa nu este monotona rotita.");
    return;
}

Console.Write("Numarul 1: ");
long first = long.Parse(Console.ReadLine()!);
long previous = first;
int rises = 0;
int drops = 0;

for (int i = 1; i < n; i++)
{
    Console.Write($"Numarul {i + 1}: ");
    long current = long.Parse(Console.ReadLine()!);

    if (previous < current)
    {
        rises++;
    }
    else if (previous > current)
    {
        drops++;
    }

    previous = current;
}

if (previous < first)
{
    rises++;
}
else if (previous > first)
{
    drops++;
}

Console.WriteLine(rises <= 1 || drops <= 1
    ? "Secventa este monotona rotita."
    : "Secventa nu este monotona rotita.");
