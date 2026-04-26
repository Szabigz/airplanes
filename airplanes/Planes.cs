using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace airplanes
{
    public class Planes
    {
        public int id { get; set; }
        public string name { get; set; }
        public string planeType { get; set; }
        public int capacity { get; set; }
        public int range { get; set; }
        public int userId { get; set; }
        public Planes(string name,string planeType,int capacity,int range)
        {
            this.name = name;
            this.planeType = planeType;
            this.capacity = capacity;
            this.range = range;
        }
    }
}
