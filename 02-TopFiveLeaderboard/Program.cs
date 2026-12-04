Random rand = new Random();
int numberOfRounds = 20;
List<int> roundLogs = new List<int>();

for (int i = 1; i <= numberOfRounds; i++)
{
    int score = rand.Next(1, 1000);
    roundLogs.Add(score);
    Console.WriteLine($"Round [{i}] Score: [{score}]");
}

roundLogs.Sort();
roundLogs.Reverse();

int[] leaderboard = new int[5];

Console.WriteLine("Leaderboard");

for (int i = 0; i < 5; i++)
{
    leaderboard[i] = roundLogs[i];
    Console.Write(leaderboard[i] + " ");
}
