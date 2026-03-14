using SOLIDPrinciples.LiskovSubstitutionPrinciple.GoodDesign;
using System;
using System.Collections.Generic;
using System.Text;

namespace SOLIDPrinciples.InterfaceSegregationPrinciple.BadDesign
{
    public class UserCart : IShoppingService
    {
        public void AddToCart(string item)
        {
            Console.WriteLine(item + " added");
        }

        public void ApplyDiscount()
        {
            Console.WriteLine("Discount Applied");
        }

        public void Checkout()
        {
            Console.WriteLine("Checkout");
        }

        public void GenerateInvoice()
        {
            throw new NotImplementedException();
        }

        public void ShipOrder()
        {
            throw new NotImplementedException();
        }
    }
}
