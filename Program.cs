using Project2.classes;
using Project2.classes.Actions.Abstracts;
using Project2.classes.animals;
using Project2.classes.notMoving;
using System.Collections.Specialized;
using System.Runtime.CompilerServices;
using System.Text;
using static System.Formats.Asn1.AsnWriter;

namespace Project2
{
    internal class Program
    {
        static void Main(string[] args)
        {

            Console.OutputEncoding = Encoding.UTF8;
            int width = 5;
            int height = 5;
            Simulation simulation = new Simulation(height, width);
            
            //simulation.ShowMap();
            Console.WriteLine();
            Console.WriteLine();
            Console.WriteLine();
            while (true)
            {
                Console.WriteLine("Что будем делать?\n1. Добавим животное\n2. Пусть все сделают ход\n3. Пусть одно существо делает ход");
                var input = Console.ReadLine();
                bool isRight = false;
                foreach(ITurnAction action in simulation.turnActions)
                {
                    if (action.isAppliable(input))
                    {
                        action.Invoke(simulation);
                        isRight = true;
                    }
                }
                    if(!isRight)
                    {
                        Console.WriteLine("Нет действия с таким номером. Давай ещё раз.");
                    }
                //simulation.NextTurn();
                //Console.WriteLine("\nДелаем шаг");
                //Console.ReadLine();
            }

            //Type type = typeof(Grass);
            //Console.WriteLine(type.Equals(typeof(Herbivore)));
        }

    }
}
