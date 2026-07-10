using System;

namespace ConsoleApp1
{
    internal partial class Cinema
    {
        private Ticket[] tickets = new Ticket[20];
        private int counter = 0;

        public void OpenCinema()
        {
            Console.WriteLine("=== Cinema Opened ===");
        }

        public void CloseCinema()
        {
            Console.WriteLine("=== Cinema Closed ===");
        }

        public void AddTicket(Ticket t)
        {
            if (counter < tickets.Length)
            {
                tickets[counter] = t;
                counter++;
            }
        }

        // اللوب بتلف على التذاكر الحقيقية فقط وتطبعها
       
    }
}