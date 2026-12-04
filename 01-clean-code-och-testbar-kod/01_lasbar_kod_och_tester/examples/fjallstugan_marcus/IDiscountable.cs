using System;
using System.Collections.Generic;
using System.Text;

namespace Fjallstugan
{
    internal interface IDiscountable
    {
        decimal GetChildDiscount(bool hasChildren, int daysStaying, decimal totalPrice);
        decimal GetMemberDiscount(bool discount, decimal totalPrice);
        decimal GetSpoiledBratDiscount(bool hasChildren, decimal totalprice);
        decimal GetWeekDiscount(int daysStaying, decimal totalPrice);
    }
}
