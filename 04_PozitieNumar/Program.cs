Console.Write("n = ");
int n = int.Parse(Console.ReadLine()!);
Console.Write("Numarul cautat: ");
long target = long.Parse(Console.ReadLine()!);
int position = -1;

for (int i = 0; i < n; i++)
{
    Console.Write($"Numarul de pe pozitia {i}: ");
    long number = long.Parse(Console.ReadLine()!);
    if (number == target && position == -1)
    {
        position = i;
    }
}

Console.WriteLine($"Pozitia: {position}");
