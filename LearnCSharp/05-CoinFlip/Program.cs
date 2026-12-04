Random rand = new Random();

int value = rand.Next(0, 2);

string result = value == 0 ? "heads" : "tails";

Console.WriteLine(value + " " + result);