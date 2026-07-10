namespace ConsoleApp1
{
    internal class IMAXTicket : Ticket
    {

        public bool Is3D {  get; set; }

        public IMAXTicket(string name, decimal price, bool is3D) : base(name, price)
        {
            Is3D = is3D;
        }
        public override decimal PriceAfterTax => Price * 1.4m;
        public override void PrintTicket()
        {
            base.PrintTicket(); // بيطبع بيانات الأب الأساسية
            Console.WriteLine($" | IMAX 3D: {(Is3D ? "Yes" : "No")}"); // بيطبع حالة الـ 3D الحقيقية
        }


        public static decimal TotalRevenue(this Ticket[] tickets)
        {
            decimal total = 0;
            foreach (var t in tickets)
            {
                if (t != null && t.IsBooked) // بنحسب التذاكر المحجوزة فعلياً فقط
                {
                    total += t.PriceAfterTax;
                }
            }
            return total;
        }
    }
}
}
