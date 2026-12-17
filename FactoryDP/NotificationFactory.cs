using System;
using System.Collections.Generic;
using System.Text;

namespace FactoryDP
{
    internal class NotificationFactory
    {
        public static INotification Create(string channel)
        {
            return channel.ToLower() switch
            {
                "email" => new EmailNotification(),
                "sms" => new SmsNotification(),
                _ => throw new ArgumentException($"Unsupported channel: {channel}")
            };
        }
    }
}