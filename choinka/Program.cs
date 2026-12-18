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
        Console.Write("Nieprawidłowa wartość. Podaj liczbę od 1 do 15: ");
    }
}

int ilosc_prezentow = 0;
Console.Write(
    "Podaj ilość prezentów:\n" +
    "(0-2) dla 3 <= wysokości <=5,\n" +
    "(0-4) dla 6 <= wysokości <= 9,\n" +
    "(0-6) dla 10 <= wysokości <= 15: ");
while (true)
{
    if (int.TryParse(Console.ReadLine(), out ilosc_prezentow) && ((wysokosc <= 5 && 0 <= ilosc_prezentow && 2 >= ilosc_prezentow) || (5 < wysokosc && wysokosc <= 9 && 0 <= ilosc_prezentow && 4 >= ilosc_prezentow) || (9 < wysokosc && wysokosc <= 15 && 0 <= ilosc_prezentow && 6 >= ilosc_prezentow)))
    {
        break;
    }
    else
    {
        Console.Write(
            "Nieprawidłowa wartość. Podaj liczb odpowienią liczbę dla swojej wysokości:\n" +
            "(0-2) dla 3 <= wysokości <=5,\n" +
            "(0-4) dla 6 <= wysokości <= 9,\n" +
            "(0-6) dla 10 <= wysokości <= 15: ");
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
            List<char> row_ozdoby = new();
            for (int k =0; k< j + 1 + i / 2 * 2; k++)
            { 
                row_ozdoby.Add(ozdoby[new Random().Next(0, ozdoby.Length)]);
            }
            Console.WriteLine(new string(' ', wysokosc - j - i/2) + '/' + new string(row_ozdoby.ToArray()) + "\\");
        }
        i++;
    }
}

if (wysokosc <= 5)
{
    Console.WriteLine(new string(' ', wysokosc) + "| |");
    if (ilosc_prezentow == 0)
    {
        Console.WriteLine(new string(' ', wysokosc) + "|_|");
    }
    else if (ilosc_prezentow == 1)
    {
        Console.WriteLine(new string(' ', wysokosc - 3) + "[@]" + "|_|");
    }
    else if (ilosc_prezentow == 2)
    {
        Console.WriteLine(new string(' ', wysokosc - 3) + "[@]" + "|_|" + "[@]");
    }
}
else if ( wysokosc <=9)
{
    Console.WriteLine(new string(' ', wysokosc) + "| |");
    Console.WriteLine(new string(' ', wysokosc) + "| |");
    if (ilosc_prezentow == 0)
    {
        Console.WriteLine(new string(' ', wysokosc) + "|_|");
    }
    else if (ilosc_prezentow == 1)
    {
        Console.WriteLine(new string(' ', wysokosc-3) + "[@]" + "|_|");
    }
    else if (ilosc_prezentow == 2)
    {
        Console.WriteLine(new string(' ', wysokosc - 3) + "[@]" + "|_|" + "[@]");
    }
    else if (ilosc_prezentow == 3)
    {
        Console.WriteLine(new string(' ', wysokosc - 6) + "[@]" + "[@]" + "|_|" + "[@]");
    }
    else if (ilosc_prezentow == 4)
    {
        Console.WriteLine(new string(' ', wysokosc - 6) + "[@]" + "[@]" + "|_|" + "[@]" + "[@]");
    }
}
else if (wysokosc <= 15)
{
    Console.WriteLine(new string(' ', wysokosc) + "| |");
    Console.WriteLine(new string(' ', wysokosc) + "| |");
    Console.WriteLine(new string(' ', wysokosc) + "| |");
    if (ilosc_prezentow == 0)
    {
        Console.WriteLine(new string(' ', wysokosc) + "|_|");
    }
    else if (ilosc_prezentow == 1)
    {
        Console.WriteLine(new string(' ', wysokosc - 3) + "[@]" + "|_|");
    }
    else if (ilosc_prezentow == 2)
    {
        Console.WriteLine(new string(' ', wysokosc - 3) + "[@]" + "|_|" + "[@]");
    }
    else if (ilosc_prezentow == 3)
    {
        Console.WriteLine(new string(' ', wysokosc - 6) + "[@]" + "[@]" + "|_|" + "[@]");
    }
    else if (ilosc_prezentow == 4)
    {
        Console.WriteLine(new string(' ', wysokosc - 6) + "[@]" + "[@]" + "|_|" + "[@]" + "[@]");
    }
    else if (ilosc_prezentow == 5)
    {
        Console.WriteLine(new string(' ', wysokosc - 9) + "[@]" + "[@]" + "[@]" + "|_|" + "[@]" + "[@]");
    }
    else if (ilosc_prezentow == 6)
    {
        Console.WriteLine(new string(' ', wysokosc - 9) + "[@]" + "[@]" + "[@]" + "|_|" + "[@]" + "[@]" + "[@]");
    }
}
