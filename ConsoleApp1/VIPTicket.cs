using System;

namespace ConsoleApp1
{
    internal class VIPTicket : Ticket
    {
        // خليناها بروبرتي بـ get و set عشان تبقى منظمة
        public bool LoungeAccess { get; set; }

        public VIPTicket(string name, decimal price, bool loungeAccess) : base(name, price)
        {
            LoungeAccess = loungeAccess; // السطر ده اللي كان ناقص عشان نخزن القيمة!
        }

        //public override void AddTicket()
        //{
        //    base.AddTicket();
        //    Console.WriteLine($" the loungeaccess {LoungeAccess}");
        //}
        public override decimal PriceAfterTax => Price * 1.4m+50;
        public override void PrintTicket()
        {
            base.PrintTicket();
            Console.WriteLine($"the loungeaccess {LoungeAccess}");
        }
    }
}