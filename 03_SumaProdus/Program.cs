Console.Write("n = ");
int n = int.Parse(Console.ReadLine()!);

if (n < 0)
{
    Console.WriteLine("n trebuie sa fie nenegativ.");
    return;
}

long sum = 0;
long product = 1;
bool productOverflow = false;
for (int i = 1; i <= n; i++)
{
    sum += i;

    if (!productOverflow)
    {
        if (product > long.MaxValue / i)
        {
            productOverflow = true;
        }
        else
        {
            product *= i;
        }
    }
}

Console.WriteLine($"Suma = {sum}");
if (productOverflow)
{
    Console.WriteLine("Produsul depaseste limita tipului long.");
}
else
{
    Console.WriteLine($"Produsul = {product}");
}
