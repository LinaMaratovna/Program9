    int[] numbers = new int[30];
        Random rnd = new Random();

        int evenCount = 0;
        int oddCount = 0;

        Console.WriteLine("Исходный массив:");

        for (int i = 0; i < numbers.Length; i++)
        {
            numbers[i] = rnd.Next(-100, 101);
            Console.Write(numbers[i] + " ");

            if (numbers[i] % 2 == 0)
                evenCount++;
            else
                oddCount++;
        }

        Console.WriteLine("\n\nРезультаты:");
        Console.WriteLine("Количество четных чисел: " + evenCount);
        Console.WriteLine("Количество нечетных чисел: " + oddCount);
