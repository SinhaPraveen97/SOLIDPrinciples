using System;
using System.Collections.Generic;
using System.Text;

namespace SOLIDPrinciples.LiskovSubstitutionPrinciple.BadDesign
{
    public class ShoppingCart
    {
        public virtual void AddItem(string item)
        {
            Console.WriteLine($"Added {item} to the shopping cart.");
        }

        public virtual void Checkout()
        {
            Console.WriteLine("Checked out the shopping cart.");
        }
    }
}
