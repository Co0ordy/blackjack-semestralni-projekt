// ============================================================
// Semestralni projekt IS - Blackjack
// Autor: Daniel Cordon
// Studijni program: Informacni management, Ekonomicka fakulta TUL
//
// Popis: terminalova hra Blackjack, hrac proti krupierovi.
// Hrac sazi zetony a v kazdem kole voli hit, stand,
// double down nebo split. Stul je zeleny jako v kasinu
// a karty jsou barevne odlisene na cervene a cerne.
// Text je bez diakritiky, aby se v terminalu nezobrazoval
// spatne kvuli kodovani.
// ============================================================

using System;                   // zakladni knihovna (Console, Random)
using System.Collections.Generic; // kvuli seznamu List<T>

class Blackjack
{
    // Generator nahodnych cisel, pouziva se pri michani balicku.
    // Je static, aby ho mohly pouzivat vsechny metody tridy.
    static Random nahoda = new Random();

    // Balicek karet pro aktualni kolo (52 karet).
    static List<Karta> balicek;

    // Index dalsi karty, ktera se ma z balicku tahnout.
    // Misto odebirajiciho seznamu jen posouvame ukazatel.
    static int dalsi;

    // Jedna hraci karta jako struktura se dvema udaji:
    // Hodnota: 2-10 ciselne karty, 11 = J, 12 = Q, 13 = K, 14 = A
    // Barva:   0 = srdce, 1 = kary (cervene),
    //          2 = piky,  3 = krize (cerne)
    struct Karta
    {
        public int Hodnota;
        public int Barva;
    }

    // Vytvori novy balicek 52 karet a zamicha ho.
    // Vola se na zacatku kazdeho kola, takze kazde kolo
    // se hraje s cerstvym balickem jako v kasinu.
    static void NovyBalicek()
    {
        balicek = new List<Karta>();

        // Dva vnorene cykly: 4 barvy x 13 hodnot = 52 karet.
        for (int barva = 0; barva < 4; barva++)
            for (int hodnota = 2; hodnota <= 14; hodnota++)
                balicek.Add(new Karta { Hodnota = hodnota, Barva = barva });

        // Michani algoritmem Fisher-Yates: prochazime balicek
        // od konce a kazdou kartu prohodime s nahodne vybranou
        // kartou z jeste nezamichane casti.
        for (int i = balicek.Count - 1; i > 0; i--)
        {
            int j = nahoda.Next(i + 1); // nahodny index 0 az i
            Karta docasna = balicek[i]; // prohozeni dvou karet
            balicek[i] = balicek[j];    // pres pomocnou promennou
            balicek[j] = docasna;
        }

        dalsi = 0; // tahneme zase od zacatku balicku
    }

    // Tahne jednu kartu z vrchu balicku a posune ukazatel.
    static Karta Tahni()
    {
        Karta karta = balicek[dalsi];
        dalsi++;
        return karta;
    }

    // Prevede kartu na text, napr. "10♥", "Q♠" nebo "A♦".
    static string NazevKarty(Karta karta)
    {
        string hodnota;
        switch (karta.Hodnota)
        {
            case 11: hodnota = "J"; break; // kluk
            case 12: hodnota = "Q"; break; // dama
            case 13: hodnota = "K"; break; // kral
            case 14: hodnota = "A"; break; // eso
            default: hodnota = karta.Hodnota.ToString(); break;
        }

        // Znaky barev, index odpovida cislu barvy karty.
        string[] znaky = { "♥", "♦", "♠", "♣" };
        return hodnota + znaky[karta.Barva];
    }

    // Vypise karty jedne ruky vedle sebe, napr. [7♥] [J♥].
    // Srdce a kary cervene, piky a krize cerne.
    // Parametr skryjDruhou slouzi pro krupiera: jeho druha
    // karta je behem kola skryta jako [??].
    static void VypisKarty(List<Karta> karty, bool skryjDruhou)
    {
        for (int i = 0; i < karty.Count; i++)
        {
            if (skryjDruhou && i == 1)
            {
                Console.ForegroundColor = ConsoleColor.White;
                Console.Write("[??] ");
                continue; // skrytou kartu dal nevypisujeme
            }

            // Barvy 0 a 1 jsou cervene, barvy 2 a 3 cerne.
            Console.ForegroundColor = karty[i].Barva < 2
                ? ConsoleColor.Red
                : ConsoleColor.Black;
            Console.Write("[" + NazevKarty(karty[i]) + "] ");
        }

        // Po vypisu vratime bilou barvu pro dalsi text.
        Console.ForegroundColor = ConsoleColor.White;
    }

    // Spocita soucet hodnot karet v ruce podle pravidel:
    // J, Q, K = 10 bodu, eso = 11 bodu, ale pokud by soucet
    // presahl 21, pocita se eso jen jako 1 bod.
    static int Soucet(List<Karta> karty)
    {
        int soucet = 0;
        int esa = 0; // pocet es v ruce, kvuli prepocitani na 1

        foreach (Karta karta in karty)
        {
            if (karta.Hodnota == 14) { soucet += 11; esa++; }
            else if (karta.Hodnota > 10) soucet += 10;
            else soucet += karta.Hodnota;
        }

        // Dokud soucet presahuje 21 a mame eso pocitane jako 11,
        // prepocitame jedno eso na 1 (odebereme 10 bodu).
        while (soucet > 21 && esa > 0)
        {
            soucet -= 10;
            esa--;
        }
        return soucet;
    }

    // Vykresli cely stul: krupiera, vsechny hracovy ruce,
    // jejich soucty a sazky a pocet zetonu.
    // Parametr aktivni oznacuje ruku, na ktere je prave rada
    // (sipka >), konecKola odhaluje krupierovu skrytou kartu.
    static void ZobrazStul(List<List<Karta>> ruce, List<int> sazky,
        int aktivni, List<Karta> krupier, int zetony, bool konecKola)
    {
        Console.Clear(); // smaze predchozi vypis
        Console.BackgroundColor = ConsoleColor.DarkGreen; // zeleny stul
        Console.ForegroundColor = ConsoleColor.White;
        Console.WriteLine("========================================");
        Console.WriteLine("            B L A C K J A C K           ");
        Console.WriteLine("========================================");
        Console.WriteLine();

        // Krupier: behem kola je druha karta skryta a soucet
        // se ukazuje az na konci kola.
        Console.Write("Krupier: ");
        VypisKarty(krupier, !konecKola);
        if (konecKola)
            Console.Write("  soucet: " + Soucet(krupier));
        Console.WriteLine();
        Console.WriteLine();

        // Vsechny hracovy ruce (po splitu jich muze byt vic).
        for (int i = 0; i < ruce.Count; i++)
        {
            Console.Write((i == aktivni && !konecKola ? "> " : "  ")
                + "Ruka " + (i + 1) + ": ");
            VypisKarty(ruce[i], false);
            Console.Write("  soucet: " + Soucet(ruce[i])
                + "   sazka: " + sazky[i]);
            Console.WriteLine();
        }

        Console.WriteLine();
        Console.WriteLine("Zetony: " + zetony);
        Console.WriteLine("----------------------------------------");
    }

    // Zjisti, jestli ma ruka par, tedy dve karty stejne
    // bodove hodnoty. Karty 10, J, Q, K se pocitaji stejne,
    // takze i napr. J a Q tvori par pro split.
    static bool JePar(List<Karta> ruka)
    {
        if (ruka.Count != 2) return false; // par musi byt presne 2 karty

        // Hodnoty 11-13 (J, Q, K) prepocitame na 10.
        int a = ruka[0].Hodnota > 10 && ruka[0].Hodnota < 14
            ? 10 : ruka[0].Hodnota;
        int b = ruka[1].Hodnota > 10 && ruka[1].Hodnota < 14
            ? 10 : ruka[1].Hodnota;
        return a == b;
    }

    // Secte vsechny aktualni sazky. Slouzi ke kontrole, jestli
    // ma hrac dost zetonu na split nebo double down.
    static int CelkemSazeno(List<int> sazky)
    {
        int celkem = 0;
        foreach (int s in sazky) celkem += s;
        return celkem;
    }

    // Zobrazi pravidla hry pres celou obrazovku.
    // Vola se na zacatku hry a kdykoliv behem kola
    // volbou 0 v menu. Po precteni se hrac vrati
    // stiskem libovolne klavesy zpatky do hry.
    static void ZobrazPravidla()
    {
        Console.Clear();
        Console.BackgroundColor = ConsoleColor.DarkGreen;
        Console.ForegroundColor = ConsoleColor.White;
        Console.WriteLine("========================================");
        Console.WriteLine("               P R A V I D L A          ");
        Console.WriteLine("========================================");
        Console.WriteLine();
        Console.WriteLine("Cil: mit soucet karet co nejbliz k 21,");
        Console.WriteLine("ale nepresahnout. Kdo presahne, prohrava.");
        Console.WriteLine();
        Console.WriteLine("Hodnoty karet: 2-10 podle cisla,");
        Console.WriteLine("J, Q, K = 10, eso = 11 nebo 1.");
        Console.WriteLine("Krupier tahne karty, dokud nema aspon 17.");
        Console.WriteLine("Blackjack (21 ze dvou karet) plati 3:2.");
        Console.WriteLine();
        Console.WriteLine("Volby v menu:");
        Console.WriteLine("1. Hit - tahnout dalsi kartu");
        Console.WriteLine("2. Stand - stat, dalsi kartu nebrat");
        Console.WriteLine("3. Double down - zdvojnasobit sazku");
        Console.WriteLine("   a tahnout pouze jednu kartu");
        Console.WriteLine("4. Split - par rozdelit na dve ruce,");
        Console.WriteLine("   kazda s vlastni sazkou");
        Console.WriteLine("0. Pravidla - tahle obrazovka");
        Console.WriteLine();
        Console.WriteLine("Pocatecni vklad si volis sam,");
        Console.WriteLine("od 1 do 1000000 zetonu.");
        Console.WriteLine("Po kazdem kole: cislo = dalsi kolo,");
        Console.WriteLine("pismeno = konec hry.");
        Console.WriteLine();
        Console.Write("Stiskni libovolnou klavesu pro navrat do hry...");
        Console.ReadKey();
    }

    // Hlavni metoda programu, tady hra zacina.
    static void Main()
    {
        // Nastaveni kodovani, aby se znaky karet (♥ ♦ ♠ ♣)
        // zobrazovaly spravne. Kdyz se to nepovede, program
        // bezi dal i bez toho (proto try/catch).
        try { Console.OutputEncoding = System.Text.Encoding.UTF8; }
        catch { }

        Console.BackgroundColor = ConsoleColor.DarkGreen;
        Console.ForegroundColor = ConsoleColor.White;
        Console.Clear();

        int zetony = 0; // pocatecni vklad si hrac zvoli sam nize

        // Statistiky cele hry: pocitaji se jednotlive ruce,
        // takze po splitu se kazda ruka zapocita zvlast.
        int vyhry = 0;   // pocet vyhranych rukou
        int prohry = 0;  // pocet prohranych rukou
        int remizy = 0;  // pocet remiz
        Console.WriteLine("*************************************");
        Console.WriteLine("************* Blackjack *************");
        Console.WriteLine("*************************************");
        Console.WriteLine("*************** Cordy ***************");
        Console.WriteLine("*************************************");
        Console.WriteLine();
        // Pravidla se ukazi hned na zacatku hry,
        // behem kola si je hrac muze znovu otevrit
        // volbou 0 v menu.
        ZobrazPravidla();
        Console.Clear();
        Console.BackgroundColor = ConsoleColor.DarkGreen;
        Console.ForegroundColor = ConsoleColor.White;

        // Po navratu z pravidel znovu vykreslime
        // hvezdickovy ramecek s nazvem hry.
        Console.WriteLine("*************************************");
        Console.WriteLine("************* Blackjack *************");
        Console.WriteLine("*************************************");
        Console.WriteLine("*************** Cordy ***************");
        Console.WriteLine("*************************************");
        Console.WriteLine();

        // --- Pocatecni vklad ---
        // Hrac si sam zvoli, s kolika zetony zacne.
        // Limit vkladu je 1 000 000 zetonu. TryParse zajisti,
        // ze program nespadne, kdyz hrac napise pismena.
        while (zetony < 1 || zetony > 1000000)
        {
            Console.Write("S kolika zetony chces zacit? (1 az 1000000): ");
            if (!int.TryParse(Console.ReadLine(), out zetony))
            {
                Console.WriteLine("To neni cislo. Zadej vklad od 1 do 1000000.");
                zetony = 0; // neplatny vstup, zeptame se znovu
            }
            else if (zetony > 1000000)
            {
                Console.WriteLine("Prepalil jsi limit! Maximalni vklad je 1000000 zetonu.");
            }
            else if (zetony < 1)
            {
                Console.WriteLine("Vklad musi byt aspon 1 zeton.");
            }
        }
        Console.WriteLine("Zacinas s " + zetony + " zetony. Hodne stesti!");
        Console.WriteLine();

        // Hlavni cyklus hry: jedno opakovani = jedno kolo.
        // Hra konci, kdyz hrac nechce pokracovat nebo mu
        // dojdou zetony.
        bool hratDal = true;
        while (hratDal && zetony > 0)
        {
            // --- Sazka ---
            // Ptame se tak dlouho, dokud hrac nezada platne
            // cislo od 1 do poctu svych zetonu. TryParse zajisti,
            // ze program nespadne, kdyz hrac napise pismena.
            int sazka = 0;
            while (sazka < 1 || sazka > zetony)
            {
                Console.Write("Zetony: " + zetony + ". Kolik sazis? ");
                if (!int.TryParse(Console.ReadLine(), out sazka))
                {
                    Console.WriteLine("To neni cislo. Zadej sazku od 1 do " + zetony + ".");
                    sazka = 0; // neplatny vstup, zeptame se znovu
                }
                else if (sazka > zetony)
                {
                    // Hrac vsadil vic, nez ma zetonu.
                    Console.WriteLine("Prepalil jsi limit! Mas jen " + zetony
                        + " zetonu, vic vsadit nemuzes.");
                }
                else if (sazka < 1)
                {
                    Console.WriteLine("Sazka musi byt aspon 1 zeton.");
                }
            }

            // --- Rozdani karet ---
            NovyBalicek();
            // Seznam rukou: normalne jedna, po splitu vice.
            List<List<Karta>> ruce = new List<List<Karta>>();
            List<int> sazky = new List<int>(); // sazka ke kazde ruce
            List<Karta> krupier = new List<Karta>();

            // Stridave rozdani jako v kasinu:
            // hrac, krupier, hrac, krupier.
            ruce.Add(new List<Karta> { Tahni() });
            krupier.Add(Tahni());
            ruce[0].Add(Tahni());
            krupier.Add(Tahni());
            sazky.Add(sazka);

            // --- Tah hrace, ruka po ruce ---
            // Cyklus for prochazi ruce; split muze behem hry
            // pridat dalsi ruku, proto se podminka ruce.Count
            // vyhodnocuje pokazde znovu.
            for (int i = 0; i < ruce.Count; i++)
            {
                bool hotovo = false;
                // Hrac voli, dokud nestoji nebo nedosahne 21.
                while (!hotovo && Soucet(ruce[i]) < 21)
                {
                    // Split a double down jsou mozne jen tehdy,
                    // kdyz ma hrac dost zetonu na dalsi sazku.
                    bool muzeSplit = JePar(ruce[i])
                        && zetony >= sazky[i] + CelkemSazeno(sazky);
                    bool muzeDouble = ruce[i].Count == 2
                        && zetony >= sazky[i] + CelkemSazeno(sazky);

                    ZobrazStul(ruce, sazky, i, krupier, zetony, false);
                    Console.WriteLine("Ruka " + (i + 1) + ":");
                    Console.WriteLine("1. Tahnout kartu (hit)");
                    Console.WriteLine("2. Stat (stand)");
                    if (muzeDouble)
                        Console.WriteLine("3. Double down (dvojnasobna sazka, jedna karta)");
                    if (muzeSplit)
                        Console.WriteLine("4. Split (rozdelit par na dve ruce)");
                    Console.WriteLine("0. Pravidla");
                    Console.Write("Volba: ");
                    string volba = Console.ReadLine();

                    if (volba == "0")
                    {
                        // Pravidla: zobrazi se a po stisku
                        // klavesy se hrac vrati do menu,
                        // rozehrana ruka se nemeni.
                        ZobrazPravidla();
                    }
                    else if (volba == "1")
                    {
                        // Hit: tahneme dalsi kartu.
                        ruce[i].Add(Tahni());
                    }
                    else if (volba == "2")
                    {
                        // Stand: hrac stoji, ruka je hotova.
                        hotovo = true;
                    }
                    else if (volba == "3" && muzeDouble)
                    {
                        // Double down: sazka se zdvojnasobi,
                        // tahne se prave jedna karta a pak se stoji.
                        sazky[i] *= 2;
                        ruce[i].Add(Tahni());
                        hotovo = true;
                    }
                    else if (volba == "4" && muzeSplit)
                    {
                        // Split: druha karta jde do nove ruky,
                        // obe ruce dostanou po jedne nove karte
                        // a nova ruka ma stejnou sazku.
                        List<Karta> nova = new List<Karta> { ruce[i][1] };
                        ruce[i].RemoveAt(1);
                        ruce[i].Add(Tahni());
                        nova.Add(Tahni());
                        ruce.Insert(i + 1, nova);   // nova ruka hned za soucasnou
                        sazky.Insert(i + 1, sazky[i]);
                    }
                    else
                    {
                        // Osetreni neplatne volby.
                        Console.WriteLine("Neplatna volba.");
                        Console.ReadKey();
                    }
                }
            }

            // --- Tah krupiera ---
            // Krupier hraje jen tehdy, kdyz aspon jedna hracova
            // ruka nepresahla 21. Tahne, dokud nema aspon 17.
            bool nejakaZije = false;
            foreach (List<Karta> ruka in ruce)
                if (Soucet(ruka) <= 21) nejakaZije = true;
            while (nejakaZije && Soucet(krupier) < 17)
                krupier.Add(Tahni());

            // --- Vyhodnoceni kola ---
            // Stul se zobrazi s odhalenou krupierovou kartou
            // a kazda ruka se vyhodnoti zvlast.
            ZobrazStul(ruce, sazky, -1, krupier, zetony, true);
            int soucetKrupiera = Soucet(krupier);

            for (int i = 0; i < ruce.Count; i++)
            {
                int soucetHrace = Soucet(ruce[i]);
                Console.Write("Ruka " + (i + 1) + ": ");

                if (soucetHrace > 21)
                {
                    // Presahnuti 21 znamena okamzitou prohru.
                    Console.WriteLine("presahl jsi 21, prohravas " + sazky[i] + ".");
                    zetony -= sazky[i];
                    prohry++; // statistiky: prohrana ruka
                }
                else if (soucetHrace == 21 && ruce[i].Count == 2
                    && ruce.Count == 1
                    && !(soucetKrupiera == 21 && krupier.Count == 2))
                {
                    // Blackjack: 21 hned ze dvou karet bez splitu,
                    // vyplaci se 3:2, tedy sazka a pul navic.
                    int vyhra = sazky[i] * 3 / 2;
                    Console.WriteLine("BLACKJACK! Vyhravas " + vyhra + ".");
                    zetony += vyhra;
                    vyhry++; // statistiky: vyhrana ruka
                }
                else if (soucetKrupiera > 21 || soucetHrace > soucetKrupiera)
                {
                    // Krupier presahl, nebo ma hrac vyssi soucet.
                    Console.WriteLine("vyhravas " + sazky[i] + "!");
                    zetony += sazky[i];
                    vyhry++; // statistiky: vyhrana ruka
                }
                else if (soucetHrace < soucetKrupiera)
                {
                    // Krupier ma vyssi soucet.
                    Console.WriteLine("krupier vyhrava, prohravas " + sazky[i] + ".");
                    zetony -= sazky[i];
                    prohry++; // statistiky: prohrana ruka
                }
                else
                {
                    // Stejny soucet: remiza, sazka se vraci.
                    Console.WriteLine("remiza, sazka se vraci.");
                    remizy++; // statistiky: remiza
                }
            }

            Console.WriteLine("Zetony: " + zetony);
            // Prubezne statistiky po kazdem kole.
            Console.WriteLine("Statistiky: vyhry " + vyhry
                + ", prohry " + prohry + ", remizy " + remizy + ".");

            // Nabidka dalsiho kola, pokud hraci zbyly zetony.
            // Staci stisknout libovolne cislo pro pokracovani,
            // libovolne pismeno hru ukonci. ReadKey cte jeden
            // stisk klavesy, takze neni potreba mackat Enter
            // ani sahat na druhy konec klavesnice pro "a".
            if (zetony > 0)
            {
                Console.Write("Hrat dalsi kolo? Cislo = ano, pismeno = konec: ");
                ConsoleKeyInfo klavesa = Console.ReadKey();
                Console.WriteLine();
                hratDal = char.IsDigit(klavesa.KeyChar);
            }
        }

        // Konec hry: bud hrac skoncil dobrovolne,
        // nebo mu dosly zetony.
        Console.WriteLine(zetony > 0
            ? "Konec hry. Odchazis s " + zetony + " zetony."
            : "Dosly ti zetony. Konec hry.");

        // Zaverecne shrnuti statistik. Uspesnost pocitame
        // jen z rozhodnutych rukou, remizy se do ni nepocitaji.
        int rozhodnute = vyhry + prohry;
        Console.WriteLine("Statistiky: vyhry " + vyhry
            + ", prohry " + prohry + ", remizy " + remizy + ".");
        if (rozhodnute > 0)
            Console.WriteLine("Uspesnost: "
                + (vyhry * 100 / rozhodnute) + " % vyhranych rukou.");

        Console.ResetColor(); // vratime puvodni barvy terminalu
    }
}
