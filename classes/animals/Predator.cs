using Project2.Interfaces;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project2.classes.animals
{
    internal class Predator:Creature
    {
        public int attackPower;
        public Predator()
        {
            attackPower = 50;
            //this.hp = 100;
            this.speed = 2;
            //Symbol = 'P';//🐺';
            target = typeof(Herbivore);
        }
       
    }
}
