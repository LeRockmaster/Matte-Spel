Console.WriteLine("En Vecka På LBS\n\n");


Console.WriteLine("Du ska nu tillbringa en vecka på LBS i klass TE25, du är så taggad!\n\n");
Boolean vann = false;

Console.WriteLine("Om du vill börja spelet tryck 1:");
Console.WriteLine("Om du vill avsluta tryck 2:");

string startval  = Console.ReadLine();

if (int.TryParse(startval, out int tal));
switch(startval)
{
    case ("1"):
        Console.Clear();  
        Console.WriteLine("Du vaknar till ljudet av väckarklockan du är fortfarande sömnig när du staplar fram till frukostbordet.");
        Console.WriteLine("Du sätter dig framför frukostbordet och börjar äta dina favoritflingor och du ser något på baksidan av flingpaketet.");
        Console.WriteLine("Det är en tävling man måste räkna ut vad medelvärdet och standardavikelsen är på antalet flingor i flera flingpaket.");
        Console.WriteLine("Priset är 300kr.");
        Console.WriteLine("Om du vill vara med på tävlingen tryck 1, om du inte vill vara med på tävlingen tryck 2.");
        TävlaEllerInte();
        break;

        case ("2"):
        Console.Clear();
        Console.WriteLine("Programet är avslutat :("); 
        break;

    default:

        Console.Clear();
        Console.WriteLine("Är du dum eller? Jag sa 1 eller 2!");
        break;
}

 static void TävlaEllerInte()
{
    string Tävlingsval = Console.ReadLine();

    switch(Tävlingsval)
    {
        case ("1"):
            Console.Clear();
  
            Console.WriteLine("Bra du börjar nu räkna.");
            Console.WriteLine("Detta är ett stickprov på 50 flingpaket, dessa är talen de fått fram:\n");

            Console.WriteLine("155 * 4");
            Console.WriteLine("158 * 5");
            Console.WriteLine("160 * 6");
            Console.WriteLine("162 * 6");
            Console.WriteLine("164 * 8");
            Console.WriteLine("166 * 6");
            Console.WriteLine("168 * 6");
            Console.WriteLine("170 * 4");
            Console.WriteLine("172 * 4");
            Console.WriteLine("174 * 1\n");

            Console.WriteLine("Du ska nu räkna ut medelvärdet och standardavikelsen.");
            Console.WriteLine("Avrunda talen till heltal.\n");
            
            Console.WriteLine("Skriv först medelvärdet, tryck sedan enter:\n");

           int MedelFlingor = int.Parse(Console.ReadLine());
            Console.WriteLine("Gör nu om samma sak med standardavikelsen:");
            int StnaviFlingor = int.Parse(Console.ReadLine());
            Console.WriteLine("Du kommer att få reda på om du vann imorgon.");

           

            if (MedelFlingor != 164)
                {
                 Boolean vann = false;
                }

            if (StnaviFlingor != 5)
            {
                Boolean vann = false;
            }

            if (MedelFlingor == 164)
            {
                Boolean vann = true;
            }

            if (StnaviFlingor == 5)
            {
                Boolean vann = true;
            }
             break;


        case ("2"):

            Console.Clear();
            Console.WriteLine("Du valde att inte tävla");
            tåg1();
            break;

        default:

            Console.Clear();
            Console.WriteLine("Jag rekomenderar dig att gå till optikern och skaffa glasögon, du ser inte ett fnatt!\n");

            Console.WriteLine("Försök igen");
            TävlaEllerInte();
            break;
    }

}

static void tåg1()
{

    Console.WriteLine("Du har nu ätit klart och går till ditt badrum för att tvätta tänderna och ducha.");
    Console.WriteLine("...");
    Thread.Sleep(1000);
    Console.WriteLine("...");
    Thread.Sleep(1000);
    Console.WriteLine("...");
    Thread.Sleep(1000);
    Console.WriteLine("...");
    Thread.Sleep(1000);
    Console.WriteLine("...\n");
    Thread.Sleep(1000);

    Console.WriteLine("Efter ca. 15 min är du klar och går till stationen.");
    Console.WriteLine("När du kommer fram ser du på tidtabellen att tåget är i tid.");
    Console.WriteLine("Du stiger på tåget sätter du dig på sätet och tar fram dina hörlurar för att lyssna på musik.");
    Console.WriteLine("Men då kommer du ihåg att du har glömt att köpa en biljet!");

    Console.WriteLine("Om du vill gömma dig tryck 1.");
    Console.WriteLine("Om du vill försöka förklara tryck 2");
}