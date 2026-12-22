Console.Write("n = ");
int n = int.Parse(Console.ReadLine()!);
int depth = 0;
int maximumDepth = 0;
bool correct = true;

for (int i = 0; i < n; i++)
{
    Console.Write($"Valoarea {i + 1} (0 deschide, 1 inchide): ");
    int value = int.Parse(Console.ReadLine()!);

    if (value == 0)
    {
        depth++;
        if (depth > maximumDepth)
        {
            maximumDepth = depth;
        }
    }
    else if (value == 1)
    {
        depth--;
        if (depth < 0)
        {
            correct = false;
        }
    }
    else
    {
        correct = false;
    }
}

if (depth != 0)
{
    correct = false;
}

if (correct)
{
    Console.WriteLine($"Secventa este corecta. Nivel maxim: {maximumDepth}");
}
else
{
    Console.WriteLine("Secventa nu este corecta.");
}
