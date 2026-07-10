using System;

namespace ConsoleApp1
{
    internal abstract class Ticket : IPrintable, IBookable, ICloneable
    {
        private static int Counter = 0;

        public string MovieName { get; set; }
        public decimal Price { get; set; }
        public int TicketId { get; set; }

        // 1. تفعيل الخاصية بشكل طبيعي لتخزين حالة الحجز
         bool Isbooked { get; set; } = false;

        public abstract  decimal PriceAfterTax
        {
            get;
        }
        bool IBookable.Isbooked { get => Isbooked; set => Isbooked = value; }

        public Ticket(string name, decimal price)
        {
            Counter++;
            TicketId = Counter;
            MovieName = name;
            Price = price;
        }

        // 2. ميثود الطباعة الموحدة (مع إضافة حالة الحجز)
        public virtual void PrintTicket()
        {
            Console.Write($"[Ticket #{TicketId}] {MovieName} | Price: {Price} | After Tax: {PriceAfterTax} | Booked: {(Isbooked ? "Yes" : "No")}");
        }

        public decimal SetPrice(decimal price)
        {
            Price = price;
            return Price;
        }

        public decimal SetPrice(decimal basePrice, decimal multiplier)
        {
            Price = basePrice * multiplier;
            return Price;
        }

        // 3. ميثود الحجز الذكي (التأكد إنها مش محجوزة مسبقاً)
         void BookTicket()
        {
            if (!Isbooked)
            {
                Isbooked = true;
            }
            else
            {
                Console.WriteLine($"\n[Error] Ticket #{TicketId} is already booked!");
            }
        }

        // 4. ميثود إلغاء الحجز (التأكد إنها محجوزة أصلاً)
         void CancelBooking()
        {
            if (Isbooked)
            {
                Isbooked = false;
            }
            else
            {
                Console.WriteLine($"\n[Error] Ticket #{TicketId} cannot be cancelled because it's not booked!");
            }
        }

        // 5. ميثود النسخ العميق المستقل (Deep Copy)
        public object Clone()
        {
            return (Ticket)this.MemberwiseClone();
        }

        bool IBookable.BookTicket()
        {
            throw new NotImplementedException();
        }

        bool IBookable.CancelBooking()
        {
            throw new NotImplementedException();
        }
    }
}