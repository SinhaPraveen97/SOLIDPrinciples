using System;
using System.Collections.Generic;
using System.Text;

namespace SOLIDPrinciples.OpenClosedPrinciple.OCPGoodExample
{
    public interface IPaymentMethod
    {
        void Pay(double amount);
    }
}
