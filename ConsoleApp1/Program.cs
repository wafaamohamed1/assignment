using System;

namespace ConsoleApp1
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== Cinema Opened ===");

            // أ. إثبات أن الكومبيلر يمنع إنشاء كائن مباشر من الأب المجرد:
            // Ticket t = new Ticket("Test", 100); // ERROR: Cannot create an instance of the abstract class 'Ticket'

            // ب. إنشاء تذكرة من كل نوع ببيانات ثابتة
            StandardTicket t1 = new StandardTicket("Inception", 80m, "A5");
            VIPTicket t2 = new VIPTicket("Avengers", 200m, true);
            IMAXTicket t3 = new IMAXTicket("Dune", 130m, true);

            // حجز التذاكر الثلاثة
            //t1.BookTicket();
            //t2.BookTicket();
            //t3.BookTicket();

            // ج. إضافة التذاكر للسينما وطباعتها عبر كلاس الـ Reporting المقسوم (Partial)
            Cinema myCinema = new Cinema();
            myCinema.AddTicket(t1);
            myCinema.AddTicket(t2);
            myCinema.AddTicket(t3);

            myCinema.PrintAllTickets();

            // د. تطبيق الـ Polymorphism: حساب السعر بعد الضريبة لكل نوع تذكرة بشكل مختلف
            Console.WriteLine("\n--- Polymorphism: Final Price per Ticket ---");
            Ticket[] ticketArray = new Ticket[] { t1, t2, t3 };

            foreach (Ticket t in ticketArray)
            {
                // كل تذكرة هتنادي الـ PriceAfterTax المخصصة ليها (Standard أو VIP أو IMAX)
                Console.WriteLine($"{t.GetType().Name} => Final Price: {t.PriceAfterTax:F2}");
            }

            // هـ. استدعاء الـ Extension Method الأولى لطباعة الفاتورة بشكل شيك
            Console.WriteLine("\n--- Extension Method: Receipt ---");
            t2.printReceipt(); // نادينها كأنها ميثود أصلية جوه التذكرة!

            // و. استدعاء الـ Extension Method الثانية لحساب إجمالي إيرادات المصفوفة
            Console.WriteLine("\n--- Extension Method: Total Revenue ---");
           // decimal total = ticketArray.TotalRevenue(); // نادينها مباشرة على المصفوفة!
           // Console.WriteLine($"Total Revenue: {total:F2}");

            // ز. إغلاق السينما
            Console.WriteLine("\n=== Cinema Closed ===");
            Console.ReadKey();
        }
    }
}