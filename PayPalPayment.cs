using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SRP_OCP
{
    public class PayPalPayment: IPaymentProcessor
    {
        public string PaymentMethod => "PayPal";
        public void ProcessPayment(decimal amount)
        {
            // Code to process PayPal payment
            Console.WriteLine($"Processing {amount} payment through PayPal.");
        }
    }
}
