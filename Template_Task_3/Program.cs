using System.Collections;
using System.Diagnostics.Metrics;
using System.Security;
using Template_Task_3.DemoClasses;
using Template_Task_3.Helpers;
using Template_Task_3.Services;
using Template_Task_3.StackAndHeap;

namespace Template_Task_3;

internal class Program
{
    // Dictionary: snabb uppslagning av produkter via produktkod (key = kod, value = produkt)
    static Dictionary<string, Product> products = new Dictionary<string, Product>();

    // Queue: FIFO — kunder betjänas i den ordning de ställde sig i kön
    static Queue<Customer> customerQueue = new Queue<Customer>();

    // Stack: LIFO — används för att kunna ångra den senaste försäljningen
    static Stack<Sale> saleHistory = new Stack<Sale>();

    static string ReadLine => Console.ReadLine() ?? string.Empty;

    static void Main(string[] args)
    {
        //ToDo implementera 
        SeedProducts();

        bool running = true;

        do
        {
            PrintMenu();

            Console.Write("Välj: ");
            string choice = ReadLine;

            Console.WriteLine();

            switch (choice)
            {
                case MenuConstants.ShowProducts:
                    PrintProducts();
                    break;

                case MenuConstants.FindProduct:
                    FindProduct();
                    break;

                case MenuConstants.AddProduct:
                    AddProduct();
                    break;

                case MenuConstants.ChangeStock:
                    ChangeStock();
                    break;

                case MenuConstants.AddCustomerToQueue:
                    AddCustomerToQueue();
                    break;

                case MenuConstants.ServeNextCustomer:
                    ServeNextCustomer();
                    break;

                case MenuConstants.PrintCustomerQueue:
                    PrintCustomerQueue();
                    break;

                case MenuConstants.SellProduct:
                    SellProduct();
                    break;

                case MenuConstants.UndoLastSale:
                    UndoLastSale();
                    break;

                case MenuConstants.PrintLog:
                    PrintLog();
                    break;

                case MenuConstants.ArrayLab:
                    ArrayLab();
                    break;

                case MenuConstants.ListLab:
                    ListLab();
                    break;

                case MenuConstants.ReverseTextLab:
                    ReverseTextLab();
                    break;

                case MenuConstants.WordCountLab:
                    WordCountLab();
                    break;

                case MenuConstants.ParenthesesLab:
                    ParenthesesLab();
                    break;

                case MenuConstants.MemoryLab:
                    MemoryLab();
                    break;

                case MenuConstants.RecursionLab:
                    RecursionLab();
                    break;

                case MenuConstants.SaveLogToFile:
                    SaveLogToFile();
                    break;

                case MenuConstants.GetBetterPrice:
                    Console.Write("Ange produktkod: ");
                    GetPriceBetter(ReadLine.ToUpper());
                    break;

                case MenuConstants.Exit:
                    running = false;
                    break;

                default:
                    Console.WriteLine("Felaktigt val.");
                    break;
            }

            Console.WriteLine();
            Console.WriteLine("Tryck på valfri tangent för att fortsätta...");
            Console.ReadKey();
            Console.Clear();
        }
        while (running);
    }

    static void PrintMenu()
    {
        Console.WriteLine(MenuConstants.Title);
        Console.WriteLine();

        foreach (MenuItem item in MenuConstants.Items)
        {
            Console.WriteLine(item);
        }

        Console.WriteLine();
    }

    #region Dictionary

    // ============================================================
    // DEL 1 - PRODUKTER OCH DICTIONARY
    // ============================================================

    static void SeedProducts()
    {
        // Exempel på hur du lägger till en produkt i dictionaryn:
        // products["KAFFE"] = new Product("KAFFE", "Kaffe", 15.00m, 50);
        //
        // TODO:
        // Lägg till minst 10 produkter i products-dictionaryn.
        // Välj egna koder, namn, priser och lagersaldon.

        products["KAFFE"] = new Product("KAFFE", "Kaffe", 15.00m, 50);
        products["JUICE"] = new Product("JUICE", "Juice", 10.00m, 100);
        products["MJÖLK"] = new Product("MJÖLK", "Mjölk", 5.00m, 25);
        products["VATTEN"] = new Product("VATTEN", "Vatten", 1.00m, 250);
        products["BRÖD"] = new Product("BRÖD", "Bröd", 8.00m, 33);
        products["KAKA"] = new Product("KAKA", "Kaka", 6.00m, 18);
        products["TÅRTA"] = new Product("TÅRTA", "Tårta", 20.00m, 7);
        products["BANAN"] = new Product("BANAN", "Banan", 3.00m, 10);
        products["ÄPPLE"] = new Product("ÄPPLE", "Äpple", 2.00m, 22);
        products["PÄRON"] = new Product("PÄRON", "Päron", 4.00m, 32);
    }

    static void PrintProducts()
    {
        Console.WriteLine("=== Produkter ===");

        // TODO:
        // Loopa igenom dictionaryn products.
        // Skriv ut varje produkt.
        // Räkna även ut totalt lagervärde.
        // Lagervärde för en produkt:
        // product.Price * product.Stock

        foreach (var product in products)
        {
            decimal stockValue = product.Value.Price * product.Value.Stock;

            Console.WriteLine($"Produktkod: {product.Value.Code}\tNamn: {product.Value.Name}\tPris: {product.Value.Price} kr\tLagersaldo: {product.Value.Stock} st\tLagervärde: {stockValue:F2} kr"); // F2, skriver ut två decimaler
        }


        // Fråga:
        // Varför passar Dictionary bra för ett produktregister?
        Console.WriteLine("Svar på frågan:\nDictionary passar bra för ett produktregister för att varje produkt är unik och gör det enklare att hitta en produkt i ett register genom att bara ange deras Key-namn istället för att till exempel loopa genom en lista.");
    }

    static void FindProduct()
    {
        // Console.Write("Ange produktkod: ");


        // TODO:
        // Hämta produktens code
        // Gör koden till stora bokstäver med .ToUpper()
        // Slå upp produkten med TryGetValue
        // Om produkten finns, skriv ut den.
        // Om produkten saknas, skriv ett felmeddelande.

        string productCode = InputHelpers.ReadProductCode("Ange produktkod: "); // ReadProductCode() kör ReadString() och gör om till ToUpper()

        if (products.TryGetValue(productCode, out Product? value))
        {
            Console.WriteLine(value);
        }
        else
        {
            Console.WriteLine($"Tyvärr, vi kunde inte hitta produkten \"{productCode}\" som du sökte efter.");
        }


        // Console.WriteLine("TODO: Implementera FindProduct.");

        // Fråga:
        // Varför är TryGetValue bättre än att skriva products[code] direkt?
        Console.WriteLine("Svar på frågan:\nTryGetValue kontrollerar om key finns (om key finns så hämtar vi värdet), vilket products[code] inte gör. Om key saknas när vi använder products[code] så kan applikationen krasha om hantering av ett exception inte hanteras korrekt.");
    }

    static void AddProduct()
    {
        // Console.WriteLine("TODO: Implementera AddProduct.");

        // TODO:
        // Läs in produktkod.
        // Gör produktkoden till stora bokstäver med .ToUpper().
        // Kontrollera om koden redan finns i products — skriv felmeddelande om den gör det.
        // Läs in namn.
        // Läs in pris (använd InputHelpers.ReadDecimal).
        // Läs in lagersaldo (använd InputHelpers.ReadInt).
        // Skapa ett Product-objekt.
        // Lägg till produkten i products-dictionaryn.
        // Lägg till ett loggmeddelande i logMessages.

        string productCode = InputHelpers.ReadProductCode("Ange den produktkod som du vill lägga till: ");

        if (products.ContainsKey(productCode)) // Finns bara behov att kontrollera om key finns, räcker med ContainsKey metoden
        {
            Console.WriteLine($"Produkt \"{productCode}\" kan inte läggas till i produktregistret. Den finns redan i registret.");
        }
        else
        {
            string productName = InputHelpers.ReadString("Ange namn på produkten: ");
            productName = char.ToUpper(productName[0]) + productName.Substring(1).ToLower(); // Den första bokstaven i versal och resten små bokstäver
            decimal productPrice = InputHelpers.ReadDecimal("Ange pris på produkten: ");
            int productStock = InputHelpers.ReadInt("Ange lagersaldo på produkten: ");

            products[productCode] = new Product(productCode, productName, productPrice, productStock);

            string message = $"Produkt \"{productName}\" (produktkod: {productCode}) har lagts till i produktregistret.";

            ConsoleHelper.LogAndDisplay(message); // Se händelseloggen -> LogMessages.PrintLog()
        }

        // Fråga:
        // Vad är nyckeln och vad är värdet i products?
        Console.WriteLine("Svar på frågan:\nNyckeln är produktkoden och värdet är Product-objektet som innehåller namn, pris och lagersaldo.");
    }

    static void ChangeStock()
    {
        // Console.WriteLine("TODO: Implementera ChangeStock.");
        // TODO:
        // Läs in produktkod.
        // Slå upp produkten med TryGetValue.
        // Läs in nytt lagersaldo från användaren.
        // Validera
        // Ändra produktens Stock. Validera även i product
        // 
        // Logga ändringen.


        string productCode = InputHelpers.ReadProductCode("Ange den produktkod som du vill ändra lagersaldo på: ");

        if (products.TryGetValue(productCode, out Product? value))
        {
            Console.WriteLine(value);
            int newStock = InputHelpers.ReadInt($"Ange nytt lagersaldo på produkten {value.Code}: ");

            // Validering
            if (newStock < 0)
            {
                Console.WriteLine("Lagersaldot kan inte vara negativt.");
            }
            else if (value.Stock == newStock)
            {
                Console.WriteLine("Det angivna lagersaldot är samma som produktens nuvarande lagersaldo.");
            }
            else
            {
                value.Stock = newStock; // Ändra produktens Stock med det nya värdet

                string message = $"Lagersaldot för produkt \"{value.Name}\" (produktkod: {value.Code}) har uppdaterats till {newStock}.";

                ConsoleHelper.LogAndDisplay(message);
            }
        }
        else
        {
            Console.WriteLine($"Tyvärr, vi kunde inte hitta produkten \"{productCode}\" som du angav.");
        }

    }

    static decimal GetPriceBad(string code)
    {
        if (code == "KAF")
        {
            return 15;
        }
        else if (code == "TE")
        {
            return 12;
        }
        else if (code == "BUL")
        {
            return 18;
        }
        else if (code == "MCK")
        {
            return 35;
        }
        else
        {
            return -1;
        }
    }

    static decimal GetPriceBetter(string code)
    {
        // TODO:
        // Skriv om GetPriceBad med en lokal Dictionary istället för if/else.
        // Samma fyra produkter och priser som i GetPriceBad ska finnas.
        // Använd TryGetValue för att slå upp priset.
        // Returnera priset om koden finns, annars -1.
        //
        // Jämför sedan de två metoderna — vad händer om du behöver lägga till
        // en femte produkt? Vilken metod är enklare att utöka?

        Dictionary<string, decimal> prices = new Dictionary<string, decimal>();

        prices["KAF"] = 15.00m;
        prices["TE"] = 12.00m;
        prices["BUL"] = 18.00m;
        prices["MCK"] = 35.00m;

        if (prices.TryGetValue(code, out decimal price))
        {
            Console.WriteLine($"Produktkod \"{code}\" har pris {price} kr");

            return price;
        }
        Console.WriteLine($"Produktkod \"{code}\" finns inte.");

        // Fråga:
        // Varför är Dictionary-lösningen bättre än många if/else-satser?
        Console.WriteLine("Svar på frågan:\nDet är mer överskådligt med en Dictionary än många if/else-satser. Det blir mer lättläst och enklare att underhålla, till exempel enklare att lägga till nya produkter och inte behöva lägga till ytterligare ett villkor och dessutom kan man söka efter priset/värdet med hjälp av key/nyckel som i det här fallet är produktkoden.");
                
        return -1; // Returnera -1 när produktkoden inte finns
    }

    #endregion

    #region Queue

    // ============================================================
    // DEL 2 - QUEUE
    // ============================================================

    static void AddCustomerToQueue()
    {
        // Console.WriteLine("TODO: Implementera AddCustomerToQueue.");

        // TODO:
        // Läs in kundens namn (använd InputHelpers.ReadString).
        // Skapa ett Customer-objekt med namnet.
        // Lägg kunden i customerQueue med Enqueue.
        // Skriv ut att kunden lagts till och vilken plats i kön de har.
        // Lägg till ett loggmeddelande i logMessages.

        string customerName = InputHelpers.ReadString("Ange kundens namn: ");

        // Skapa Customer-objekt med namnet
        Customer customer = new Customer(customerName);

        customerQueue.Enqueue(customer);

        string message = $"Kunden {customerName} har lagts till i kön.\nPlats i kön: {customerQueue.Count}";

        ConsoleHelper.LogAndDisplay(message);


        // Fråga:
        // Vad betyder FIFO?
        Console.WriteLine("Svar på frågan:\nFIFO = First In First Out.");
    }

    static void ServeNextCustomer()
    {
        // Console.WriteLine("TODO: Implementera ServeNextCustomer.");

        // TODO:
        // Kontrollera om customerQueue är tom — skriv meddelande om den är det.
        // Om den inte är tom:
        // Använd Dequeue för att ta bort och hämta den första kunden.
        // Skriv ut vilken kund som blev betjänad.
        // Lägg till ett loggmeddelande i logMessages.

        if (customerQueue.Count == 0)
        {
            Console.WriteLine("Det finns ingen kö.");
        }
        else
        {
            Customer servedCustomer = customerQueue.Dequeue();

            string message = $"Kunden {servedCustomer.Name} blev betjänad.";

            ConsoleHelper.LogAndDisplay(message);
        }

        // Fråga:
        // Varför passar Queue bättre än Stack för en kundkö?
        Console.WriteLine("Svar på frågan:\nQueue hanterar i den ordning de ställer sig i kön (FIFO - First In First Out), medans i en Stack så hamnar den senaste först i kön.");
    }

    static void PrintCustomerQueue()
    {
        Console.WriteLine("=== Kundkö ===");

        // TODO:
        // Om customerQueue är tom, skriv att kön är tom.
        // Annars: loopa igenom customerQueue med en räknare.
        // Skriv ut platsnummer, namn och tidsstämpel för varje kund.
        //
        // Exempel:
        // 1. Kalle (2026-05-26 10:01)
        // 2. Greta (2026-05-26 10:02)
        // 3. Stina (2026-05-26 10:03)
        //
        // Tips: foreach fungerar på Queue utan att ta bort elementen.

        // Console.WriteLine("TODO: Implementera PrintCustomerQueue.");

        if (customerQueue.Count == 0)
        {
            Console.WriteLine("Det finns ingen kö.");
        }
        else
        {
            int counter = 1;

            foreach (Customer customer in customerQueue)
            {
                Console.WriteLine($"{counter}. {customer}");
                counter++;
            }
        }
    }

    #endregion

    #region Stack

    // ============================================================
    // DEL 3 - STACK OCH FÖRSÄLJNING
    // ============================================================

    static void SellProduct()
    {
        // TODO:
        // Kontrollera om customerQueue är tom — skriv meddelande om den är det.
        // Använd Peek för att se vilken kund som står först (utan att ta bort dem).
        // Läs in produktkod.
        // Slå upp produkten med TryGetValue.
        // Kontrollera att produkten finns i lager (Stock > 0).
        // Minska produktens Stock med 1.
        // Skapa ett Sale-objekt med produktinfo och kundens namn.
        // Lägg Sale-objektet på saleHistory med Push.
        // Lägg till ett loggmeddelande i logMessages.
        //
        // Extra:
        // Bestäm om kunden ska tas bort från kön efter köp eller inte.
        // Motivera ditt val i kommentar.

        // Console.WriteLine("TODO: Implementera SellProduct.");

        if (customerQueue.Count == 0)
        {
            Console.WriteLine("Det finns ingen kö.");
        }
        else
        {
            Customer customerInfo = customerQueue.Peek();
            string nextCustomerName = customerInfo.Name;

            Console.WriteLine($"Näst på tur i kön: {nextCustomerName}");

            string productCode = InputHelpers.ReadProductCode("Ange produktkod: "); 

            if (products.TryGetValue(productCode, out Product? value))
            {
                if (value.Stock > 0)
                {
                    value.Stock--;

                    Sale sale = new Sale(value.Code, value.Name, value.Price, nextCustomerName);

                    saleHistory.Push(sale);

                    customerQueue.Dequeue(); // Jag väljer att ta bort kunden ur kön efter köp, så nästa kund hamnar först i kön.

                    string message = $"Kunden {nextCustomerName} har köpt produkt \"{value.Name}\". Lagersaldot är nu {value.Stock}. Kunden {nextCustomerName} tas bort ur kön.";
                    
                    ConsoleHelper.LogAndDisplay(message);
                }
                else
                {
                    Console.WriteLine($"Tyvärr är produkt {value.Name} slutsåld.");
                }
            }
            else
            {
                Console.WriteLine($"Tyvärr, vi kunde inte hitta produkten \"{productCode}\" som du sökte efter.");
            }
        }

            // Fråga:
            // Varför sparar vi försäljningar i en Stack?
            Console.WriteLine("Svar på frågan:\nVi sparar försäljningar i en Stack så den senaste försäljningen hamnar först i listan.");
    }

    static void UndoLastSale()
    {
        // Console.WriteLine("TODO: Implementera UndoLastSale.");

        // TODO:
        // Kontrollera om saleHistory är tom — skriv meddelande om den är det.
        // Om den inte är tom:
        // Använd Pop för att hämta och ta bort senaste försäljningen.
        // Slå upp produkten i products med försäljningens ProductCode.
        // Öka produktens Stock med 1.
        // Logga vad som ångrades i logMessages.

        if (saleHistory.Count == 0)
        {
            Console.WriteLine("Det finns ingen säljhistorik.");
        }
        else
        {
            Sale lastSale = saleHistory.Peek();  // Vill hämta och inte ta bort förrän vi har hittat produkten i vår products Dictionary

            string productCode = lastSale.ProductCode;

            if (products.TryGetValue(productCode, out Product? value))
            {
                value.Stock++;

                saleHistory.Pop(); // Ta bort senaste försäljningen

                string message = $"Den senaste försäljningen av produkt \"{value.Name}\" har ångrats. Lagersaldot har uppdaterats till {value.Stock}.";

                ConsoleHelper.LogAndDisplay(message);
            }
            else
            {
                Console.WriteLine($"Produkt \"{productCode}\" hittas inte.");
            }
        }

        // Fråga:
        // Vad betyder LIFO?
        Console.WriteLine("Svar på frågan:\nLIFO - Last In First Out");
    }

    static void ReverseTextLab()
    {
        Console.WriteLine("=== Stack-labb: vänd text ===");
        Console.WriteLine("TODO: Implementera ReverseTextLab.");

        // TODO:
        // Läs in en text från användaren.
        // Skriv ut texten bakofram använd en lämplig collektion.
    }

    #endregion

    #region List

    // ============================================================
    // DEL 4 - LIST
    // ============================================================

    static void PrintLog()
    {
        // Console.WriteLine("=== Logg ===");

        // TODO:
        // Om logMessages är tom, skriv "Inga loggmeddelanden finns."
        // Annars: loopa igenom logMessages och skriv ut varje meddelande.

        // Console.WriteLine("TODO: Implementera PrintLog.");
        LogMessages.PrintLog();

        // Fråga:
        // Varför passar List bra för loggmeddelanden?
        Console.WriteLine("Svar på frågan:\nList fungerar bättre än t.ex. Array då List är dynamisk och kan växa/minska på storleken enklare än Array där det är fast storlek.");
    }

    static void ListLab()
    {
        Console.WriteLine("=== List-labb ===");

        List<string> shoppingList = new List<string>();

        PrintListInfo(shoppingList, "Start");

        shoppingList.Add("Mjölk");
        PrintListInfo(shoppingList, "Efter Mjölk");

        shoppingList.Add("Bröd");
        PrintListInfo(shoppingList, "Efter Bröd");

        shoppingList.Add("Smör");
        PrintListInfo(shoppingList, "Efter Smör");

        shoppingList.Add("Ost");
        PrintListInfo(shoppingList, "Efter Ost");

        shoppingList.Add("Yoghurt");
        PrintListInfo(shoppingList, "Efter Yoghurt");

        shoppingList.Remove("Smör");
        PrintListInfo(shoppingList, "Efter Remove");

        // TODO:
        // Lägg till minst 4 egna varor med en loop.

        for (int i = 0; i < 5; i++) // Frågar efter 5 varor (vill visa att Capacity ökar till 16 vid Count 9)
        {
            string item = InputHelpers.ReadString($"Ange vara {i + 1}: ");

            shoppingList.Add(item);

            PrintListInfo(shoppingList, $"Efter {item}");
        }

        // Skriv ut hela listan.

        Console.WriteLine("\n=== Inköpslista ===");

        foreach (string item in shoppingList)
        {
            Console.WriteLine($"{item}");
            
        }

        // Fråga 1:
        // Vad betyder Count?
        Console.WriteLine("Svar 1:\nCount visar antalet element som finns i List.");

        // Fråga 2:
        // Vad betyder Capacity?
        Console.WriteLine("Svar 2:\nCapacity visar antalet element som får plats i List.");

        // Fråga 3:
        // Varför ökar inte Capacity med exakt 1 varje gång?
        Console.WriteLine("Svar 3:\nIstället för att utöka Capacity på List efter varje ökning av Count så fördubblar man lagringsutrymmet vid behov.");

        // Fråga 4:
        // Minskar Capacity automatiskt när element tas bort?
        Console.WriteLine("Svar 4:\nNej, Capacity minskar inte automatiskt när element tas bort.");
    }

    static void PrintListInfo(List<string> list, string message)
    {
        Console.WriteLine($"{message}: Count = {list.Count}, Capacity = {list.Capacity}");
    }

    #endregion

    #region Array

    // ============================================================
    // DEL 5 - ARRAY
    // ============================================================

    static void ArrayLab()
    {
        Console.WriteLine("=== Array-labb ===");

        string[] weekdays = ["Måndag", "Tisdag", "Onsdag", "Torsdag", "Fredag"];

        // TODO:
        // Skriv ut alla veckodagar med en for-loop.
        // Tips: använd weekdays.Length för att veta hur många element det finns.

        Console.WriteLine("\n=== For ===");

        for (int i = 0; i < weekdays.Length; i++)
        {
            Console.WriteLine(weekdays[i]);
        }

        // TODO:
        // Skriv ut alla veckodagar med foreach.

        // Console.WriteLine("TODO: Implementera utskrifter i ArrayLab.");

        Console.WriteLine("\n=== Foreach ===");

        foreach (string day in weekdays)
        {
            Console.WriteLine(day);
        }

        // Fråga 1:
        // När passar en array bättre än en List?
        Console.WriteLine("Svar 1:\nArray passar bättre än List när man vet antalet element från början och inte kräver att storleken är dynamiskt.");

        // Fråga 2:
        // Vad händer om du försöker skriva weekdays[5]?
        Console.WriteLine("Svar 2:\nVi får ett error då arrayen weekdays har data mellan index 0 - 4. Index 5 ligger då utanför rangen.");

        // Fråga 3:
        // Varför måste arrayens storlek anges från början?
        Console.WriteLine("Svar 3:\nArrayens storlek måste anges från början för att den har en fast storlek och det går inte att ändra i efterhand.");
    }

    #endregion

    #region Blandat_Stack_Heap_mm

    // ============================================================
    // DEL 6 - DICTIONARY SOM RÄKNARE
    // ============================================================

    static void WordCountLab()
    {
        Console.WriteLine("=== Dictionary-labb: räkna ord ===");

        Console.WriteLine("Skriv en mening:");
        string text = ReadLine;

        //ToDo: Skriv koden för CountWords
        Dictionary<string, int> wordCounts = CountWords(text);

        Console.WriteLine("Resultat:");

        foreach (KeyValuePair<string, int> pair in wordCounts)
        {
            Console.WriteLine($"{pair.Key}: {pair.Value}");
        }

        // Fråga:
        // Varför passar Dictionary bra när vi ska räkna ord?
        Console.WriteLine("Svar på frågan:\nDictionary passar bra här för vi kan spara varje unikt ord som en key. Det blir enkklare att söka efter ord och uppdatera dess värden.");
    }

    static Dictionary<string, int> CountWords(string text)
    {
        Dictionary<string, int> wordCounts = new Dictionary<string, int>();

        // TODO:
        // Dela upp text i ord med string.Split.
        // Separera på: mellanslag (ett eller flera), punkt, !, ?, :, ;
        // Tips: string[] words = text.Split(new char[] { ' ', '.', '!', '?', ':', ';' },
        //                                   StringSplitOptions.RemoveEmptyEntries);
        //
        // Loopa igenom orden.
        // Gör varje ord till gemener med .ToLower() så att "Hej" och "hej" räknas som samma.
        // Om ordet redan finns i wordCounts → öka värdet med 1.
        // Annars → lägg till ordet med värdet 1.


        string[] words = text.Split(new char[] { ' ', '.', '!', '?', ':', ';' },
                          StringSplitOptions.RemoveEmptyEntries);

        foreach (string word in words)
        {
            string wordLowerCase = word.ToLower();

            if (wordCounts.TryGetValue(wordLowerCase, out int _)) // Behöver inte hämta värde/value här därför _
            {
                wordCounts[wordLowerCase]++;
            }
            else
            {
                wordCounts.Add(wordLowerCase, 1);
            }    
        }

        // Fråga:
        // Vad är nyckeln och vad är värdet i wordCounts?
        Console.WriteLine("Svar på frågan:\nNyckeln (key) är ordet och värdet (value) är hur många gånger ordet förekommer i textsträngen som användaren har skrivit.");

        return wordCounts;
    }

    // ============================================================
    // DEL 7 - PARENTESKONTROLL - Använd lämpliga datastrukturer
    // ============================================================

    static void ParenthesesLab()
    {
        Console.WriteLine("=== Kontrollera parenteser ===");

        // Testfall att prova:
        // ([{}])                         true
        // ({)}                           false
        // List<int> lista = new();       true
        // (]                             false
        // ((()))                         true
        // (()                            false
        // (                              false
        // )                              false
        Console.WriteLine("Skriv en kodrad eller parentessträng:");
        string input = ReadLine;

        //ToDo skriv koden för CheckParantheses
        bool isCorrect = CheckParentheses(input);

        if (isCorrect)
        {
            Console.WriteLine("Strängen är välformad.");
        }
        else
        {
            Console.WriteLine("Strängen är INTE välformad.");
        }


    }

    static bool CheckParentheses(string text)
    {
        // TODO:
        // Använd en Stack<char> och en Dictionary<char, char>.
        //
        // Tips Dictionary:
        // Låt dictionaryn mappa varje stängande parentes till sin matchande öppnare.
        // Det gör matchningskontrollen till en enkel uppslagning istället för flera if-satser.
        //
        // Tips Stack:
        // Stacken håller reda på vilka öppnare du sett men ännu inte stängt.
        // Tänk på vad LIFO innebär här — varför är det precis rätt egenskap för det här problemet?
        //
        // Fråga:
        // Varför är Dictionary + Stack bättre än bara Stack med if/else för matchningen?
        Console.WriteLine("Svar på frågan:\nDet är smidigare att använda en Dictionary eftersom vi kan använda en key för att hitta det matchande värdet än att behöva skriva massa if/else-satser. Det blir mer skalbart också ifall vi vill kontrollera fler tecken än bara parenteser.");

        Dictionary<char, char> parentheses = new Dictionary<char, char>()
        {
            {')', '(' },
            {']', '[' },
            {'}', '{' }
        };

        Stack<char> stack = new Stack<char>();

        foreach (char c in text)
        {
            if (c == '(' || c == '[' || c == '{') // Öppnande parentes
            {
                stack.Push(c);
            }
            else if (c == ')' || c == ']' || c == '}') // Stängande parentes
            {
                if (stack.Count == 0)
                {
                    return false;
                }
                if (stack.Peek() != parentheses[c]) // När senaste öppnande parentes inte matchar med stängande parentes
                {
                    return false;
                }
                stack.Pop(); // När stängande parentes matchar med öppnande parentes -> ta bort från stacken
            }
        }

        return stack.Count == 0; // När stacken är tom så har alla parenteser matchat med varandra med en tillhörande öppnande och stängande parentes.
    }

    // ============================================================
    // DEL 8 - STACKEN OCH HEAPEN
    // ============================================================

    static void MemoryLab()
    {
        Console.WriteLine("=== Value type: int ===");

        int number1 = 10;
        int number2 = number1;

        number2 = 99;

        Console.WriteLine($"number1: {number1}");
        Console.WriteLine($"number2: {number2}");

        Console.WriteLine();
        Console.WriteLine("=== Value type: struct ===");

        ScoreValue score1 = new ScoreValue(10);
        ScoreValue score2 = score1;

        score2.Points = 99;

        Console.WriteLine($"score1.Points: {score1.Points}");
        Console.WriteLine($"score2.Points: {score2.Points}");

        Console.WriteLine();
        Console.WriteLine("=== Reference type: class ===");

        ScoreReference refScore1 = new ScoreReference(10);
        ScoreReference refScore2 = refScore1;

        refScore2.Points = 99;

        Console.WriteLine($"refScore1.Points: {refScore1.Points}");
        Console.WriteLine($"refScore2.Points: {refScore2.Points}");

        Console.WriteLine();
        Console.WriteLine("=== Reference type: Product ===");

        Product product1 = new Product("KAF", "Kaffe", 15, 20);
        Product product2 = product1;

        product2.Stock = 0;

        Console.WriteLine(product1);
        Console.WriteLine(product2);

        // Fråga 1:
        // Varför ändras inte number1 när number2 ändras?
        Console.WriteLine("Svar 1:\nInt är en value type där number1 och number2 är helt två separata data som lagras i stacken. Så när vi tilldelar number1 till number2 så kopieras värdet, men de är separata kopior.");

        // Fråga 2:
        // Varför ändras inte score1.Points när score2.Points ändras?
        Console.WriteLine("Svar 2:\nSamma här. Struct är en value type. Datan i den ena kopieras till den andra, två separata kopior.");

        // Fråga 3:
        // Varför ändras product1.Stock när product2.Stock ändras?
        Console.WriteLine("Svar 3:\nClass är en reference type där både product1.Points och product2.Points pekar mot samma referens i heapen. Så det som kopieras är själva referensen och inte själva objektet som value type gör.");

        // Fråga 4:
        // Är Product en value type eller reference type?
        Console.WriteLine("Svar 4:\nProduct är en reference type då det är en class.");

        // Fråga 5:
        // Vad ligger på heapen i Product-exemplet?
        Console.WriteLine("Svar 5:\nProduct-objektet (Code, Name, Price och Stock) ligger på heapen.");

        // Fråga 6:
        // Vad innebär det att två variabler kan peka på samma objekt?
        Console.WriteLine("Svar 6:\nDet vill säga ifall vi ändrar värdet på ena variabeln så kommer även den andra variabeln att ändras då de båda variablerna pekar mot samma objekt, alltså innehåller referenser till samma objekt i heapen.");

        // Fråga 7:
        // Vad är skillnaden mellan stacken i minnet och Stack<T> som datastruktur?
        Console.WriteLine("Svar 7:\nStacken i minnet är hur programmet sköter sitt interna minne, den som har koll på vilka anrop och metoder som körs. Medan Stack<T> är en datastruktur som programmerare använder i sin kod för att lösa problem.");
    }

    #endregion

    #region ExtraUppgifter


    // ============================================================
    // DEL 9 - REKURSION OCH ITERATION EXTRA om tid finns
    // ============================================================

    static void RecursionLab()
    {
        Console.WriteLine("=== Rekursion och iteration ===");

        Console.Write("Ange n: ");

        if (!int.TryParse(ReadLine, out int n))
        {
            Console.WriteLine("Du måste skriva ett heltal.");
            return;
        }

        if (n <= 0)
        {
            Console.WriteLine("n måste vara större än 0.");
            return;
        }

        Console.WriteLine();
        Console.WriteLine($"RecursiveOdd({n}) = {RecursiveOdd(n)}");

        // TODO:
        // När du har implementerat metoderna nedan kan du avkommentera raderna.

        Console.WriteLine($"recursiveeven({n}) = {RecursiveEven(n)}");
        Console.WriteLine($"iterativeeven({n}) = {IterativeEven(n)}");
        Console.WriteLine($"factorialrecursive({n}) = {FactorialRecursive(n)}");
        Console.WriteLine($"sumrecursive({n}) = {SumRecursive(n)}");
        Console.WriteLine($"sumiterative({n}) = {SumIterative(n)}");
        Console.WriteLine($"fibonaccirecursive({n}) = {FibonacciRecursive(n)}");
        Console.WriteLine($"fibonacciiterative({n}) = {FibonacciIterative(n)}");

        Console.WriteLine();
        Console.WriteLine("Trace av rekursion:");
        RecursiveOddWithTrace(n);

        Console.WriteLine();
        Console.WriteLine("Trace med indrag (visar rekursionsdjup):");
        RecursiveOddWithDepth(n, 0);

        // Fråga 1:
        // Vad är ett basfall?
        Console.WriteLine("Svar 1:\nEtt basfall är ett villkor som gör att metoden avslutas vid rekursion.");

        // Fråga 2:
        // Varför måste en rekursiv metod ha ett basfall?
        Console.WriteLine("Svar 2:\nOm vi inte har ett basfall så skulle metoden fortsätta att anropa sig själv oändligt gånger tills programmet krashar.");

        // Fråga 3:
        // Vad händer på stacken när en metod anropar sig själv?
        Console.WriteLine("Svar 3:\nVarje anrop sparas på stacken tills metoden är klar och returnerar sitt värde.");

        // Fråga 4:
        // Vilken version är mest minnesvänlig: rekursion eller iteration? Varför?
        Console.WriteLine("Svar 4:\nIteration är mest minnesvänlig då den använder loopar istället för att spara massa anrop på stacken.");
    }

    static int RecursiveOdd(int n)
    {
        if (n <= 0)
        {
            throw new ArgumentException("n måste vara större än 0.");
        }
        else if (n == 1)
        {
            return 2;
        }
        else
        {
            return RecursiveOdd(n - 1) + 2;
        }
    }

    static int RecursiveEven(int n)
    {
        // TODO:
        // Om n <= 0, kasta ArgumentException med meddelandet "n måste vara större än 0."
        // Om n == 1, returnera 2.
        // Annars returnera RecursiveEven(n - 1) + 2.
        //
        // Exempel:
        // RecursiveEven(1) = 2
        // RecursiveEven(2) = 4
        // RecursiveEven(3) = 6

        if (n <= 0)
        {
            throw new ArgumentException("n måste vara större än 0");
        }
        else if (n == 1)
        {
            return 2;
        }
        else
        {
            return RecursiveEven(n - 1) + 2;
        }
    }

    static int IterativeEven(int n)
    {
        // TODO:
        // Om n <= 0, kasta ArgumentException.
        // Använd en for-loop för att räkna fram det n:te jämna talet.
        //
        // Exempel:
        // IterativeEven(1) = 2
        // IterativeEven(2) = 4
        // IterativeEven(3) = 6
        if (n <= 0)
        {
            throw new ArgumentException("n måste vara större än 0.");
        }

        int result = 0;

        for (int i = 1; i <= n; i++)
        {
            result += 2;
        }

        return result;
    }

    static int FactorialRecursive(int n)
    {
        // TODO:
        // Fakultet:
        // 5! = 5 * 4 * 3 * 2 * 1 = 120
        //
        // Om n < 0, kasta ArgumentException.
        // Om n == 0 eller n == 1, returnera 1.
        // Annars returnera n * FactorialRecursive(n - 1).

        if (n < 0)
        {
            throw new ArgumentException("n får inte vara mindre än 0.");
        }
        else if (n == 0 || n == 1)
        {
            return 1;
        }
        else
        {
            return n * FactorialRecursive(n - 1);
        }
    }

    static int SumRecursive(int n)
    {
        // TODO:
        // Summera alla tal från 1 till n med rekursion.
        //
        // SumRecursive(5)
        // = 5 + 4 + 3 + 2 + 1
        // = 15

        if (n < 0)
        {
            throw new ArgumentException("n får inte vara mindre än 0.");
        }
        else if (n == 0)
        {
            return 0;
        }
        else
        {
            return n + SumRecursive(n - 1);
        }
    }

    static int SumIterative(int n)
    {
        // TODO:
        // Summera alla tal från 1 till n med en loop.

        if (n < 0)
        {
            throw new ArgumentException("n får inte vara mindre än 0.");
        }

        int sum = 0;

        for (int i = 1; i <= n; i++)
        {
            sum += i;
        }

        return sum;
    }

    static int FibonacciRecursive(int n)
    {
        // TODO:
        // Fibonacci:
        // 0, 1, 1, 2, 3, 5, 8, 13 ...
        //
        // Om n < 0, kasta ArgumentException.
        // Om n == 0, returnera 0.
        // Om n == 1, returnera 1.
        // Annars returnera FibonacciRecursive(n - 1) + FibonacciRecursive(n - 2).

        if (n < 0)
        {
            throw new ArgumentException("n får inte vara mindre än 0.");
        }
        else if (n == 0)
        {
            return 0;
        }

        else if (n == 1)
        {
            return 1;
        }
        else
        {
            return FibonacciRecursive(n - 1) + FibonacciRecursive(n - 2);
        }
    }

    static int FibonacciIterative(int n)
    {
        // TODO:
        // Implementera Fibonacci med loop.
        // Denna version ska vara mer minnesvänlig än den rekursiva.

        if (n < 0)
        {
            throw new ArgumentException("n får inte vara mindre än 0.");
        }
        else if (n == 0)
        {
            return 0;
        }

        else if (n == 1)
        {
            return 1;
        }
        else
        {
            int prev = 0;
            int curr = 1;

            for (int i = 2; i <= n; i++)
            {
                int next = prev + curr;

                prev = curr;
                curr = next;
            }

            return curr;
        }
    }

    static int RecursiveOddWithTrace(int n)
    {
        Console.WriteLine($"Anropar RecursiveOddWithTrace({n})");

        if (n == 1)
        {
            Console.WriteLine("Basfall nått. Returnerar 1.");
            return 1;
        }

        int result = RecursiveOddWithTrace(n - 1) + 2;

        Console.WriteLine($"RecursiveOddWithTrace({n}) returnerar {result}");

        return result;
    }

    static int RecursiveOddWithDepth(int n, int depth)
    {
        string indentation = new string(' ', depth * 2); // Varje gång metoden anropar sig själv ökar depth med 1. Om depth = 0 blir det 0 mellanslag, om depth = 1 blir det 2 mellanslag osv.

        Console.WriteLine($"{indentation}RecursiveOddWithDepth({n})");

        // TODO:
        // Lägg till basfall: om n == 1, skriv ut med indrag att basfallet nåtts och returnera 1.
        // Annars: anropa RecursiveOddWithDepth(n - 1, depth + 1) rekursivt.
        // Spara resultatet, skriv ut med indrag vad metoden returnerar, och returnera resultatet.
        // Jämför utskriften med RecursiveOddWithTrace — vad tillför indraget?

        if (n == 1) // När n = 1 avslutas rekursionen. När basfallet är uppnått så börjar resultaten skickas tillbaka
        {
            Console.WriteLine($"{indentation}Basfall uppnått. Returnerar 1.");
            return 1;
        }
        else
        {
            int result = RecursiveOddWithDepth(n - 1, depth + 1) + 2;

            Console.WriteLine($"{indentation}Returnerar {result}.");

            return result;
        }

        // Varje nytt metodanrop går ett steg nedåt, och varje return går ett steg tillbaka uppåt.
    }

    // ============================================================
    // DEL 10 - FILHANTERING, EXTRA
    // ============================================================

    static void SaveLogToFile()
    {
        // TODO:
        // Kontrollera om logMessages är tom — skriv meddelande om den är det.
        // Annars: spara alla loggmeddelanden till en fil som heter "logg.txt".
        // Skriv ut hur många rader som sparades och var filen finns.
        //
        // Tips:
        // File.WriteAllLines("logg.txt", logMessages);
        // Console.WriteLine($"Sparade {logMessages.Count} rader till logg.txt");

        // Console.WriteLine("TODO: Implementera SaveLogToFile.");

        LogMessages.SaveLogToFile();
        
    }

    #endregion
}
