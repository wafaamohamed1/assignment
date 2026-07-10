using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp1
{
    internal partial class Cinema
    {
        public void PrintAllTickets()
        {
            for (int i = 0; i < counter; i++)
            {
                tickets[i].PrintTicket();
            }
        }
    }
}
