
using System;

class Program
{
    // Question 3
    static void PrintWelcomeMessage()
    {
        Console.WriteLine("Welcome to the Library!");
    }

    // Question 4
    static void PrintBookTitle(string title)
    {
        Console.WriteLine("Book title: " + title);
    }

    // Question 5
    static void AddBonusPages(int pages)
    {
        pages += 50;
    }

    // Question 6
    static void ApplyDiscount(double[] prices)
    {
        prices[0] -= 5;
    }

    // Question 7
    static void AddBonusPagesByRef(ref int pages)
    {
        pages += 50;
    }

    // Question 8
    static void ReplaceArray(ref double[] prices)
    {
        prices = new double[] { 10.0, 12.5, 15.0 };
    }

    // Question 9
    static void PrintBookInfo(string title, int pages = 300)
    {
        Console.WriteLine("Title: " + title + ", Pages: " + pages);
    }

    static void Main(string[] args)
    {
        // Question 1
        double[] prices = { 25.5, 40.0, 33.75 };
        Console.WriteLine("Q1: " + prices[1]);

        // Question 2
        int[,] shelfCopies = {
            { 3, 5 },
            { 1, 4 }
        };
        Console.WriteLine("Q2: " + shelfCopies[1, 0]);

        // Question 3
        Console.Write("Q3: ");
        PrintWelcomeMessage();

        // Question 4
        Console.Write("Q4: ");
        PrintBookTitle("Clean Code");

        // Question 5
        int pages = 400;
        AddBonusPages(pages);
        Console.WriteLine("Q5: " + pages);

        // Question 6
        double[] discountPrices = { 25.5, 40.0 };
        ApplyDiscount(discountPrices);
        Console.WriteLine("Q6: " + discountPrices[0]);

        // Question 7
        int bonusPages = 400;
        AddBonusPagesByRef(ref bonusPages);
        Console.WriteLine("Q7: " + bonusPages);

        // Question 8
        ReplaceArray(ref discountPrices);
        Console.WriteLine("Q8: " + discountPrices.Length);

        // Question 9
        Console.WriteLine("Q9:");
        PrintBookInfo("Clean Code");
        PrintBookInfo("C# Basics", 450);

        // Question 10
        Console.WriteLine("Q10:");
        PrintBookInfo(pages: 500, title: "Programming");
    }
}

