using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Székek_Termekben
{
    public class Room
    {
        public int Capacity { get; set; }
        public string Name { get; set; }
        public List<Chair> Chairs { get; set; }

        public Room()
        {
            Chairs = new List<Chair>();
        }

        public override string ToString()
        {
            return $"szoba neve: {Name} | kapacitása: {Capacity} | székek:: \n{String.Join('\n', Chairs)}";
        }
    }
}
