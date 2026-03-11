// See https://aka.ms/new-console-template for more information
int[] myArray = { 1, 4, 6, 2, 1, 7, 4, 6, 2, 8 }
;

static int FirstUniqIterativ(int[] myArray)
{

    // 1. Erklær et array, resArray, som kan indeholde bool og af samme længde som myArray

    // skriv kode her
    bool[] resArray = new bool[myArray.Length];
    //Array.Fill(resArray, false);
    for(int i = 0; i <resArray.Length; i++)
    {
        //resArray.SetValue(false, i);
        resArray[i] = false;
    }

    void IsUniq(int index)
    {
        // 2. Lav en metode, IsUniq, som løber myArray igennem og undersøger om tal er uniks på et
        //   givent indeks (parameteren) 
        //   Resultatet af undersøgelse af om tallet er unikt, gemmes i resArray på indekspositionen
        //   angivet ved parameteren indeks.

        // skriv kode her
        bool res = true; 
        for(int i =0; i<myArray.Length; i++)
        {
            if ( i != index   && myArray[i]== myArray[index] )
            {
                res = false; 
            }
        }
        resArray[index] = res;
    }
    // 3. Lav nogle programlinjer, som  anvender Task til at kalde metoden IsUniq
    // og som på den måde afvikles parallelt.
    // Overvej om der er brug for synkronisering af programmet

    //skriv kode her
    List<Task> tasks = new List<Task>();
    for(int index = 0; index < myArray.Length; index++)
    {
        int i = index; 
        tasks.Add(Task.Run(() => IsUniq(i)));
    }
    Task.WaitAll(tasks.ToArray());

    // 4. Gennemløb resArray og returner det første indeks, som er true og dermed
    // indeholder et unikt tal. Hvis der ikke forekommer et unikt tal returneres -1

    //skriv kode her
    return Array.IndexOf(resArray, true);


    //return -1;
}


    int indeksUnik = FirstUniqIterativ(myArray);

    Console.WriteLine(myArray[indeksUnik]);
    Console.ReadLine();


// 6. Lav ligeledes en alternativ løsning for FirstUniqIterativ, hvor der anvendes Parallel.For
