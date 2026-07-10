using System;

namespace ConsoleApp1
{
    internal class StandardTicket : Ticket
    {
        public string SeatNumber { get; set; }

        public StandardTicket(string name, decimal price, string seatNumber) : base(name, price)
        {
            SeatNumber = seatNumber;
        }

        // الميثود الجديدة اللي بتطبع بشكل خاص بالتذكرة العادية

        //public override void AddTicket( )
        //{
        //    base.AddTicket();
        //    Console.WriteLine($"seat number is {SeatNumber}");
        //}

        public override decimal PriceAfterTax => Price*1.5m;
        public override void PrintTicket()
        {
            base.PrintTicket();
            Console.WriteLine($"the seat number is {SeatNumber}");
        }

        internal void BookTicket()
        {
            throw new NotImplementedException();
        }
    }

}