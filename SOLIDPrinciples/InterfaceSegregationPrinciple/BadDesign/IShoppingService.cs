using System;
using System.Collections.Generic;
using System.Text;

namespace SOLIDPrinciples.InterfaceSegregationPrinciple.BadDesign
{
    public interface IShoppingService
    {
        void AddToCart(string item);
        void Checkout();
        void ApplyDiscount();
        void GenerateInvoice();
        void ShipOrder();
    }
}
