namespace ConsoleApp1
{
    internal interface IBookable
    {
        bool  Isbooked{ get; set; }

         bool BookTicket();
         bool CancelBooking();

    }
}
