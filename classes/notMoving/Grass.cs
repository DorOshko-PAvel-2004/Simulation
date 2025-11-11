using Project2.classes.animals;
using Project2.Interfaces;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project2.classes.notMoving
{
    internal class Grass:Entity, IHarmful
    {
        public int HP { get; set; }
        public Grass(int health)
        {
            HP = health;
            //Symbol = 'G';//'🌱';
        }
        public void GetHarm(Map map, Point point, Creature creature)
        {
            map.KillEntity(point);
            Console.WriteLine($"\nСъели траву на координате {point.X}:{point.Y}");
            if(creature is IHarmful harmful)
            {
                harmful.HP += HP; 
            }
            return;
        }
    }
}
