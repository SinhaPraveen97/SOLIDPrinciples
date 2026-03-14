using System;
using System.Collections.Generic;
using System.Text;

namespace SOLIDPrinciples.InterfaceSegregationPrinciple.GoodDesign
{
    public class AdminService : IInvoice, IShipping
    {
        public void GenerateInvoice()
        {
            Console.WriteLine("Invoice generated");
        }

        public void ShipOrder()
        {
            Console.WriteLine("Order shipped");
        }
    }
}
