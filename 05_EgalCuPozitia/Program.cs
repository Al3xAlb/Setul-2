Console.Write("n = ");
int n = int.Parse(Console.ReadLine()!);
int count = 0;

for (int position = 0; position < n; position++)
{
    Console.Write($"Numarul de pe pozitia {position}: ");
    long number = long.Parse(Console.ReadLine()!);
    if (number == position)
    {
        count++;
    }
}

Console.WriteLine($"Numere egale cu pozitia lor: {count}");
