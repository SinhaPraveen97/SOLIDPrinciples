using System;
using System.Collections.Generic;
using System.Text;

namespace SOLIDPrinciples.OpenClosedPrinciple.OCPGoodExample
{
    public class PaymentFactory
    {
        private Dictionary<string, IPaymentMethod> _payments;

        public PaymentFactory()
        {
            _payments = new Dictionary<string, IPaymentMethod>
            {
                {"UPI", new UPIPayment() },
                {"WALLET" , new WalletPayment() },
                {"CREDITCARD", new CreditCardPayment() }

            };
        }

        public IPaymentMethod GetPaymentMethod(string type)
        {
            type = type.ToUpper();
            if(_payments.ContainsKey(type))
            {
                return _payments[type];
            }
            throw new Exception("Invalid Payment Type");
        }
    }
}
