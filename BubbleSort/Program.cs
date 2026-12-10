int[] randomNumArray = new int[7];
Random random = new Random();
int exchangeVal = 0;

Console.Write("L'array è: [ ");
for (int i = 0; i < randomNumArray.Length; i++)
{
    randomNumArray[i] = random.Next(255);
    Console.Write($"{randomNumArray[i]} ");
}
Console.Write("]");

for (int i = 1; i <= randomNumArray.Length; i++)
{
    for (int j = 0; j < randomNumArray.Length - 1; j++)
    {
        if (randomNumArray[j] > randomNumArray[j + 1])
        {
            exchangeVal = randomNumArray[j];
            randomNumArray[j] = randomNumArray[j + 1];
            randomNumArray[j + 1] = exchangeVal;
        }
    }
}
Console.WriteLine();
Console.Write("Sorted array: [ ");
for (int i = 0; i < randomNumArray.Length; i++)
{
    Console.Write($"{randomNumArray[i]} ");
}
Console.Write("]");
