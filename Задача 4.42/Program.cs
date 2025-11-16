
Console.Write("Введите число x: ");
double x = Convert.ToDouble(Console.ReadLine());
Console.Write("Введите число y: ");
double y = Convert.ToDouble(Console.ReadLine());

//double i;
//i = a % 5;

if (x > 2 & y > 2)
{
    Console.WriteLine($"Точка попадает в область.");
}
else
{
    Console.WriteLine($"Всё не то.");
}