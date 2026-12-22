Console.Write("n = ");
int n = int.Parse(Console.ReadLine()!);

if (n <= 0)
{
    Console.WriteLine("n trebuie sa fie pozitiv.");
    return;
}

Console.Write("Numarul 1: ");
long number = long.Parse(Console.ReadLine()!);
long minimum = number;
long maximum = number;

for (int i = 1; i < n; i++)
{
    Console.Write($"Numarul {i + 1}: ");
    number = long.Parse(Console.ReadLine()!);

    if (number < minimum)
    {
        minimum = number;
    }

    if (number > maximum)
    {
        maximum = number;
    }
}

Console.WriteLine($"Minim = {minimum}");
Console.WriteLine($"Maxim = {maximum}");
