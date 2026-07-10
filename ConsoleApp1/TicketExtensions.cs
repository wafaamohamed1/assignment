

namespace ConsoleApp1;

internal static class TicketExtensions
{
    public static void printReceipt(this Ticket t)
    {
        Console.WriteLine("========== RECEIPT ==========");
        Console.WriteLine($"  Movie   : {t.MovieName}");
        Console.WriteLine($"  Price   : {t.Price}");
        Console.WriteLine($"  Final   : {t.PriceAfterTax:F2}"); 
      //  Console.WriteLine($"  Status  : {(t.Isbooked ? "Booked" : "Not Booked")}");
        Console.WriteLine("=============================");

    }
}

