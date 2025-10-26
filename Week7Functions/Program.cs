string hello = "hello, world!";

string panic = "Don't panic!";

PrintStringFiveTimes(hello, 3);
PrintStringFiveTimes(panic, 6);
PrintStringFiveTimes("Polina", 8);
static void PrintStringFiveTimes(string someString, int amountOfPrints)
{
    for (int i = 0; i < amountOfPrints; i++)
    {
        Console.WriteLine(someString);
    }
}