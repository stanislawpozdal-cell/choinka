Console.Write("Podaj wysokość choinki (3-15): ");

char[] ozdoby = { '*', 'o', 'x', 'O', 'X','@' };
int wysokosc;

while (true)
{
    if (int.TryParse(Console.ReadLine(), out wysokosc) && 3 <= wysokosc && 15 >= wysokosc)
    {
        break;
    }
    else
    {
        Console.WriteLine("Nieprawidłowa wartość. Podaj liczbę od 1 do 15.");
    }
}

Console.WriteLine(new string(' ',wysokosc)+ " *");

for (int i = 1; i <= wysokosc*2; )
{
    for (int j = 0; j < 2; j++)
    {
        if (i == wysokosc*2 +1)
        {
            i++;
            break;
        }
        if (i %2 ==0 && i != 0 )
        {
            Console.WriteLine(new string(' ', wysokosc - i/2)+ "/" + new string('_',i+1) + "\\");
        }
        else 
        {
            char[] row_ozdoby = new char[j + 1 + i / 2 * 2  ];
            for (int k =0; k< j + 1 + i / 2 * 2; k++)
            { 
                row_ozdoby[k] = ozdoby[new Random().Next(0, ozdoby.Length)];
            }
            Console.WriteLine(new string(' ', wysokosc - j - i/2) + '/' + new string(row_ozdoby) + "\\");
        }
        i++;
    }
}

if (wysokosc <= 5)
{
    Console.WriteLine(new string(' ', wysokosc) + "| |");
    Console.WriteLine(new string(' ', wysokosc-4) + "[@]" + new string(' ', 1) + "|_|" + new string(' ', 1) + "[@]");
    
}
else if ( wysokosc <=9)
{
    Console.WriteLine(new string(' ', wysokosc) + "| |");
    Console.WriteLine(new string(' ', wysokosc) + "| |");
    Console.WriteLine(new string(' ', wysokosc - 4) + "[@]" + new string(' ', 1) + "|_|" + new string(' ', 1) + "[@]");
}
else if (wysokosc <= 15)
{
    Console.WriteLine(new string(' ', wysokosc) + "| |");
    Console.WriteLine(new string(' ', wysokosc) + "| |");
    Console.WriteLine(new string(' ', wysokosc) + "| |");
    Console.WriteLine(new string(' ', wysokosc - 4) + "[@]" + new string(' ', 1) + "|_|" + new string(' ', 1) + "[@]");
}
