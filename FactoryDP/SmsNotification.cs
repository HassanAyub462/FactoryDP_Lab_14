using System;
using System.Collections.Generic;
using System.Text;

namespace FactoryDP
{
    internal class SmsNotification : INotification
    {
        public void Send(string message)
        {
            Console.WriteLine($"SMS sent: {message}");
        }
    }
}
