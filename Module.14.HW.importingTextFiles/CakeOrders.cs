using System;
using System.Collections.Generic;
using System.Text;

namespace Module._14.HW.importingTextFiles
{
    public class CakeOrders
    {
        //You will need to create a class and an object to hold the orders as well.You can call it CakeOrders. (10 points)
        public CakeOrders(string name, string dec, string des)
        {
            OrderName = name;
            OrderDesign = des;
            OrderDecoration = dec;
        }


        public string OrderName { get; set; }
        public string OrderDecoration { get; set; }
        public string OrderDesign { get; set; }
    }
}
