var rand = new Random();

int rightNumber = rand.Next(1, 7);

Console.WriteLine("Welcome to the Number Guessing game!");
Console.WriteLine("How does it works: a number randomly generated (numbers from 1 to 6) and you suppose to guess it!");
while (true)
{
    Console.Write("Insert a number: ");
    string guessTry = Console.ReadLine() ?? string.Empty;
    if (int.TryParse(guessTry, out int number) == true)
    {
        if (number > 6 || number <= 0)
        {
            Console.WriteLine("Please, enter a number between 1 and 6");
            continue;
        }
        if (number != rightNumber)
        {
            Console.WriteLine("Oh no, unfortunately your guess is wrong.");
            continue;
        }
        Console.WriteLine($"Congratulations, you guess '{guessTry}' is right!");
        break;
    }
    else
    {
        Console.WriteLine("Invalid value, please insert a valid number.");
    }

}