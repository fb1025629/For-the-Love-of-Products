for (int a = 1; a < 13; a++)
{
    Console.WriteLine("");
    for (int b = 1; b < 13; b++)
    {
        int c = b * a;
        switch (c)
        {
            case < 10:
                Console.Write($"[  {c}]");
                break;
            case < 100:
                Console.Write($"[ {c}]");
                break;
            case >= 100:
                Console.Write($"[{c}]");
                break;
        }
    }
}