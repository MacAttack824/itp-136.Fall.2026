using System;
using System.Collections.Generic;
using System.Text;

namespace Module._14.HW.importingTextFiles
{
    public class CakeOrders
    {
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
