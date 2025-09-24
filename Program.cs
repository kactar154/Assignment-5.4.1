



Console.WriteLine("Please Enter in the number you want to see digits of");
int digit = Convert.ToInt32(Console.ReadLine()) ;
Console.WriteLine($"the number of digits in {digit}");
DisplayDigits(digit);

static void DisplayDigits(int num)
{
    if (num == 0)
        return;

    DisplayDigits(num / 10); // Recursive call with the number divided by 10
    Console.Write(num % 10+ "  ");
}


