using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

public class OrderedFoodItem : FoodItem

{
    public int QtyOrdered { get; set; }
    public double SubTotal { get; set; }

    public OrderedFoodItem(
    string name,
    string desc,
    double price,
    string customise,
    int qty,
    double subTotal
) : base(name, desc, price, customise)
    {
        QtyOrdered = qty;
        SubTotal = subTotal;
    }



    public double CalculateSubtotal()
    {
        return SubTotal;
    }

    public override string ToString()
    {
        return $"OrderedFoodItem {{ QtyOrdered={QtyOrdered}, SubTotal={SubTotal} }}";
    }
}