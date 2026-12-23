static void Task1()
{
    List<int> list = new List<int>();
    Console.Write("Сколько будет чисел в массиве: ");
    int a = Convert.ToInt32(Console.ReadLine());

    while (a > 0)
    {
        a -= 1;
        Console.Write("Введите число: ");
        int b = Convert.ToInt32(Console.ReadLine());
        list.Add(b);
    }
    Console.Write("Массив: ");
    foreach (int i in list)
    {
        Console.Write($"{i} ");
    }
}

static void Task2()
{
    List<int> list = new List<int>();
    Console.Write("Сколько будет чисел в массиве: ");
    int a = Convert.ToInt32(Console.ReadLine());
    for (int i = 0; i < a; i++)
    {
        list.Add(0);
    }
    int b = 1;

    while (a >= b)
    {
        int c = Convert.ToInt32(Console.ReadLine());
        if (b % 2 == 0)
        {
            list[a - (b + 1) / 2] = c;
        }
        else
        {
            list[b / 2 - 1] = c;
        }
        b++;
    }

    for (int i = 0; i < list.Count; i++)
    {
        Console.Write($"{list[i]} ");
    }
    Console.WriteLine();
}

static void Task3()
{
    int[,] arr = new int[10, 10];
    int sum = 0;
    int a = 1;
    int maxSum = 0;

    for (int i = 0; i < 10; i++)
        for (int j = 0; j < 10; j++)
            arr[i, j] = i * 10 + j + 1;
    for (int i = 0; i < 10; i++)
    {
        for (int j = 0; j < 10; j++)
        {
            Console.Write($"{arr[i, j],4}");
        }
        Console.WriteLine();
    }
    for (int i = 0; i < 10; i++)
    {
        for (int j = 0; j < 10; j++)
            sum += arr[i, j];

        Console.WriteLine($"Сумма {a} строки: {sum}");
        if (sum > maxSum) maxSum = sum;
        a++;
        sum = 0;
    }

    a = 1;
    long maxProd = 0;

    for (int j = 0; j < 10; j++)
    {
        long umnoj = 1;
        for (int i = 0; i < 10; i++)
            umnoj *= arr[i, j];

        Console.WriteLine($"Произведение {a} столбца: {umnoj}");
        if (umnoj > maxProd) maxProd = umnoj;
        a++;
    }

    Console.WriteLine($"Максимальная сумма: {maxSum}");
    Console.WriteLine($"Максимальное произведение: {maxProd}");
}