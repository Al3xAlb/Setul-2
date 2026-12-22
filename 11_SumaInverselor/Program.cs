Console.Write("n = ");
int n = int.Parse(Console.ReadLine()!);
decimal sum = 0;
bool hasZero = false;

for (int i = 0; i < n; i++)
{
    Console.Write($"Numarul {i + 1}: ");
    decimal number = decimal.Parse(Console.ReadLine()!);

    if (number == 0)
    {
        hasZero = true;
    }
    else
    {
        sum += 1m / number;
    }
}

if (hasZero)
{
    Console.WriteLine("Suma nu este definita deoarece secventa contine zero.");
}
else
{
    Console.WriteLine($"Suma inverselor = {sum}");
}
