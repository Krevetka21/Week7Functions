
int a = 5;
int b = 6;

Add(a, b);
Add(10, 100);
Add(57575, 6868);
 
Multiply(a, b);
Multiply(10, 100);
Multiply(8, 52);

Subtract(a, b);
Subtract(1000, 100);
Subtract(80, 52);

Divide(a, b);
Divide(1000, 100);
Divide(365, 52);

static void Add(int x, int y)
{
    Console.WriteLine($"{x} + {y} = {x + y}");
}

static void Multiply(int x , int y)
{
    Console.WriteLine ($"{x} * {y} = {x * y}");
}

static void Subtract( int x, int y)
{
    Console.WriteLine($"{x} - {y} = {x - y}");
}

static void Divide(int x, int y)
{
    Console.WriteLine($"{x} / {y} = {x / y}");
}