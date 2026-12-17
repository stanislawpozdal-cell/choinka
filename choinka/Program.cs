Console.Write("Podaj wysokość choinki: ");

int wysokosc = int.Parse(Console.ReadLine());

Console.WriteLine(new string(' ',wysokosc)+ "*");

for (int i = 0; i < wysokosc; )
{
    for (int j = 0; j < 2; j++)
    {
        if (i == wysokosc)
        {
            break;
        }
        Console.WriteLine(new string(' ',wysokosc - j -1 - i/3)+ '/' + new string('@',(j*2 +2) + i/3 *2) + "\\");
        i++;
    }
}
