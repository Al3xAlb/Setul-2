Console.Write("n = ");
int n = int.Parse(Console.ReadLine()!);

if (n < 0)
{
    Console.WriteLine("n trebuie sa fie nenegativ.");
    return;
}

long sum = 0;
long product = 1;
for (int i = 1; i <= n; i++)
{
    sum += i;
    product *= i;
}

Console.WriteLine($"Suma = {sum}");
Console.WriteLine($"Produsul = {product}");
