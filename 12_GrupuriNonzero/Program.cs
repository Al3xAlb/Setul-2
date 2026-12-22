Console.Write("n = ");
int n = int.Parse(Console.ReadLine()!);
int groupCount = 0;
bool insideGroup = false;

for (int i = 0; i < n; i++)
{
    Console.Write($"Numarul {i + 1}: ");
    long number = long.Parse(Console.ReadLine()!);

    if (number == 0)
    {
        insideGroup = false;
    }
    else if (!insideGroup)
    {
        groupCount++;
        insideGroup = true;
    }
}

Console.WriteLine($"Grupuri de numere diferite de zero: {groupCount}");
