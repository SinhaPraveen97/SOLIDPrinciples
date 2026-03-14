using System;
using System.Collections.Generic;
using System.Text;

namespace SOLIDPrinciples.LiskovSubstitutionPrinciple.GoodDesign
{
    public interface ICart
    {
        void AddItem(string item);
    }
}
