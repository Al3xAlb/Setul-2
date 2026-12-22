Console.Write("n = ");
int n = int.Parse(Console.ReadLine()!);

if (n < 1)
{
    Console.WriteLine("n trebuie sa fie cel putin 1.");
}
else if (n > 92)
{
    Console.WriteLine("n trebuie sa fie cel mult 92 pentru tipul long.");
}
else if (n == 1)
{
    Console.WriteLine("f1 = 0");
}
else
{
    long previous = 0;
    long current = 1;

    for (int i = 3; i <= n; i++)
    {
        long next = previous + current;
        previous = current;
        current = next;
    }

    Console.WriteLine($"f{n} = {current}");
}
