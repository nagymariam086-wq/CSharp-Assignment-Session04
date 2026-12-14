using System;

class Program
{
    // Q3
    static void PrintWelcomeMessage()
    {
        Console.WriteLine("Welcome to the Library!");
    }

    // Q4
    static void PrintBookTitle(string title)
    {
        Console.WriteLine("Book title: " + title);
    }

    // Q5
    static void AddBonusPages(int pages)
    {
        pages += 50;
    }

    // Q6
    static void ApplyDiscount(double[] prices)
    {
        prices[0] -= 5;
    }

    // Q7
    static void AddBonusPagesByRef(ref int pages)
    {
        pages += 50;
    }

    // Q8
    static void ReplaceArray(ref double[] prices)
    {
        prices = new double[] { 10.0, 12.5, 15.0 };
    }

    // Q9
    static void PrintBookInfo(string title, int pages = 300)
    {
        Console.WriteLine("Book: " + title + " | " + pages + " pages");
    }

    static void Main()
    {
        // Q1
        double[] prices1 = { 25.5, 40.0, 33.75 };
        Console.WriteLine(prices1[1]);

        // Q2
        int[,] shelfCopies = new int[2, 2];
        shelfCopies[0, 0] = 3;
        shelfCopies[0, 1] = 5;
        shelfCopies[1, 0] = 1;
        shelfCopies[1, 1] = 4;
        Console.WriteLine(shelfCopies[1, 0]);

        // Q3
        PrintWelcomeMessage();

        // Q4
        PrintBookTitle("Clean Code");

        // Q5
        int pages = 400;
        AddBonusPages(pages);
        Console.WriteLine(pages);
        // Expected: 400
        // pages is int so the method works on a copy
// the original stays 400, the change is lost after the method ends

        // Q6
        double[] prices = { 25.5, 40.0 };
        ApplyDiscount(prices);
        Console.WriteLine(prices[0]);
        // Expected: 20.5
        // array is a reference type, both variables point to the same array
// so changing prices[0] inside the method changes the real one

        // Q7
        int pages2 = 400;
        AddBonusPagesByRef(ref pages2);
        Console.WriteLine(pages2);
        // Output: 450
        // Different from Q5 because ref passes the variable itself, not a copy,
        // so the method changes the original value.

        // Q8
        ReplaceArray(ref prices);
        Console.WriteLine(prices.Length);
        // Output: 3
        // With ref the method can make the variable point to a new array,
        // so the old array (length 2) is replaced by the new one (length 3).

        // Q9
        PrintBookInfo("Clean Code");
        PrintBookInfo("Clean Code", 464);

        // Q10
        PrintBookInfo(pages: 464, title: "Clean Code");
    }
}
