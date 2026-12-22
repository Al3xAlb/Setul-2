Console.Write("n = ");
int n = int.Parse(Console.ReadLine()!);

if (n <= 0)
{
    Console.WriteLine("Secventa nu este bitonica rotita.");
    return;
}

Console.Write("Numarul 1: ");
long first = long.Parse(Console.ReadLine()!);
long previous = first;
int firstDirection = 0;
int lastDirection = 0;
int peaks = 0;
int valleys = 0;

for (int i = 1; i < n; i++)
{
    Console.Write($"Numarul {i + 1}: ");
    long current = long.Parse(Console.ReadLine()!);
    int direction = current > previous ? 1 : current < previous ? -1 : 0;

    if (direction != 0)
    {
        if (firstDirection == 0)
        {
            firstDirection = direction;
        }
        else
        {
            CountDirectionChange(lastDirection, direction, ref peaks, ref valleys);
        }

        lastDirection = direction;
    }

    previous = current;
}

int wrapDirection = first > previous ? 1 : first < previous ? -1 : 0;
if (firstDirection != 0 && lastDirection != 0)
{
    if (wrapDirection == 0)
    {
        CountDirectionChange(lastDirection, firstDirection, ref peaks, ref valleys);
    }
    else
    {
        CountDirectionChange(lastDirection, wrapDirection, ref peaks, ref valleys);
        CountDirectionChange(wrapDirection, firstDirection, ref peaks, ref valleys);
    }
}

Console.WriteLine(peaks <= 1 && valleys <= 1
    ? "Secventa este bitonica rotita."
    : "Secventa nu este bitonica rotita.");

static void CountDirectionChange(int from, int to, ref int peaks, ref int valleys)
{
    if (from == 1 && to == -1)
    {
        peaks++;
    }
    else if (from == -1 && to == 1)
    {
        valleys++;
    }
}
