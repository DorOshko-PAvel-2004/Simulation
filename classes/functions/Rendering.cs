using Project2.classes.animals;
using Project2.classes.notMoving;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;

namespace Project2.classes.functions
{
    internal class Rendering
    {
        private Dictionary<Type, string> entitySymbols = new Dictionary<Type, string>();
        public Rendering()
        {
            entitySymbols.Add(typeof(Tree), "T");
            entitySymbols.Add(typeof(Rock), "R");
            entitySymbols.Add(typeof(Grass), "G");
            entitySymbols.Add(typeof(Predator), "P");
            entitySymbols.Add(typeof(Herbivore), "H");

        }
        public void ShowMap(Map map)
        {
            //this.MemberwiseClone();
            Console.Write("    ");
            (int height, int width) = map.GetSize();
            for (int w = 0; w < width; w++)
            {
                Console.Write($"{w / 10}{w % 10} ");
            }
            Console.WriteLine();

            for (int h = 0; h < height; h++)
            {
                //боковая координата с выравниванием
                Console.Write($"{h:d2}│");
                for (int w = 0; w < width; w++)
                {
                    Console.Write("  ");
                    var point = new Point(h, w);
                    if (map.ContainsEntity(point))
                    {
                        DrawEntity(map.GetEntity(point).GetType());
                        //TODO убрать Symbol в Entity
                    }
                    else
                    {
                        Console.Write("-");
                    }
                }
                Console.WriteLine("│");
            }
        }
        private void DrawEntity(Type entityType)
        {
            if(entitySymbols.ContainsKey(entityType))
            {
                Console.Write(entitySymbols[entityType]);
            }
            else
            {
                Console.Write("-1");
            }

        }
    }
}
