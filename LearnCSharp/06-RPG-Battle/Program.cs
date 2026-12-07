Random rand = new Random();

int monsterHealth = 10;
int heroHealth = 10;

do
{
    int heroAttack = rand.Next(1, 11);
    monsterHealth -= heroAttack;
    Console.WriteLine($"Monster was damaged and lost [{heroAttack}] and now has [{monsterHealth}] health");
    if (monsterHealth <= 0)
    {
        Console.WriteLine("Hero Wins!");
        break;
    }
    int monsterAttack = rand.Next(1, 11);
    heroHealth -= monsterAttack;
    Console.WriteLine($"Hero was damaged and lost [{monsterAttack}] and now has [{heroHealth}] health");
    if (heroHealth <= 0)
    {
        Console.WriteLine("Monster Wins!");
        break;
    }
}
while (true);
