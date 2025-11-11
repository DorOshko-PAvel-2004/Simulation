using Project2.classes;
using Project2.classes.animals;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project2.Interfaces
{
    internal interface IHarmful
    {
        int HP { get; set; }
        public void GetHarm(Map map, Point point, Creature creature);
    }
}
