// See https://aka.ms/new-console-template for more information
using Battle_Simulator;

Console.WriteLine("Welcome to the ultimate couple battle!");
Console.WriteLine("In left corner, we have Kenneth, armed with his trusty pillow!");
Console.WriteLine("And in the right corner, the fierce Julia, wielding a mighty frying pan!");
Console.WriteLine("Who will win?\n");

var fighter = new KennethPlayer();
var Boss = new JuliaBoss();



void fighterAttack()
{
    Random rand = new Random();
    int damage = rand.Next(0, 61);
    Boss.HP -= damage;
    if (Boss.HP < 0) Boss.HP = 0;
    Console.WriteLine($"Kenneth attacks Julia with his pillow, dealing {damage} damage! Julia's HP is now {Boss.HP}.");
}

void bossAttack()
{
    Random rand = new Random();
    int damage = rand.Next(0, 61);
    fighter.HP -= damage;
    if (fighter.HP < 0) fighter.HP = 0;
    Console.WriteLine($"Julia attacks Kenneth with her frying pan, dealing {damage} damage! Kenneth's HP is now {fighter.HP}.");
}
void WinnerCheck()
{
    if (Boss.HP == 0)
    {
        Console.WriteLine("Kenneth wins the battle with his superior pillow skills!");
    }
    else if (fighter.HP == 0)
    {
        Console.WriteLine("Julia wins the battle with her superior strength!");
    }
    else
    {
        Start();
    }
}

void Start()
{
    fighter.DisplayInfo();
    Console.WriteLine("");
    Boss.DisplayInfo();
    Console.WriteLine("");
    fighterAttack();
    Console.WriteLine("");
    bossAttack();
    Console.WriteLine("");
    WinnerCheck();
}

Start();