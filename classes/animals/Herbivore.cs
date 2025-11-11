using Project2.classes.notMoving;
using Project2.Interfaces;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project2.classes.animals
{
    internal class Herbivore:Creature, IHarmful
    {
        public int HP { get; set; }
        public Herbivore()
        {
            this.speed = 1;
            HP = 100;
            //Symbol = 'H';//🐑';
            target = typeof(Grass);
        }

        public void GetHarm(Map map, Point point, Creature creature)
        {
            if(creature is Predator predator)
            {
                HP -= predator.attackPower;
            }
            Console.WriteLine($"\nРанена овца на координате {point.X}:{point.Y}");
            if (HP<=0)
            {
                map.KillEntity(point);
                Console.WriteLine($"\nУбита овца на координате {point.X}:{point.Y}");
            }
            return;
        }
        

    }
}
