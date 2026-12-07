using System;
using System.Collections.Generic;
using System.Text;

namespace Module._14.HW.importingTextFiles
{
    public class Decorations
    {
        public Decorations(string line)
        {
            var split = line.Split(',');
            DecorationID = Convert.ToInt32(split[0]);
            DecorationItem = split[1];
        }

        public int DecorationID { get; set; }
        public string DecorationItem { get; set; }
    }
}
