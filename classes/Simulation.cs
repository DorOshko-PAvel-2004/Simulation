using Project2.classes.Actions;
using Project2.classes.Actions.Abstracts;
using Project2.classes.animals;
using Project2.classes.functions;
using Project2.classes.notMoving;
using Project2.Interfaces;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace Project2.classes
{
    //TODO сделать отдельный метод для нахождения целей в Creature//подумать//
    internal class Simulation:ITurn,IInit
    {
        //int animalCount = 0;
        public Map map;
        public Rendering rendering = new();
        public IAction[] initActions = new IInitAction[] { new GenerateEntitiesAction(1)};
        public IAction[] turnActions = new ITurnAction[] { new AddChosenEntityAction(1), new NextStepAction(2), new NextTurnAction(3)};

        Stack<(Point, Creature)> moveEntities = new();


        public Simulation(int h,int w) 
        {
            map = new Map(h,w);
        }
        public void GenerateEntities()
        {
            //for (int i = 0; i < 5; i++)
            //{
            //    simulation.AddEntity(new Tree());
            //}
            //for (int i = 0; i < 2; i++)
            //{
            //    simulation.AddEntity(new Rock());
            //}
            //for (int i = 0; i < 5; i++)
            //{
            //    int grassHealth = i + 50;
            this.AddEntity(new Grass(50));
            //}
            this.AddEntity(new Herbivore());
            this.AddEntity(new Predator());
        }
        public void NextTurn()
        {
            if (moveEntities.Count == 0)
            {
                moveEntities = map.MapToCreatureStack();
            }
            var entity = moveEntities.Pop();
            if (map.ContainsEntity(entity.Item1))
            {
                entity.Item2.makeMove(map, entity.Item1);
            }
            rendering.ShowMap(map);
        }
        public void NextStep()
        {
            if (moveEntities.Count == 0)
            {
                moveEntities = map.MapToCreatureStack();
            }
            while(moveEntities.Count!=0)
            {
                var entity = moveEntities.Pop();
                if(map.ContainsEntity(entity.Item1))
                {
                    entity.Item2.makeMove(map, entity.Item1);
                }

                //moveEntities.Pop();
            }
            /*foreach (var element in _map)
            //{
            //    if (element.Value is Creature)
            //    {
            //        Creature creature = (Creature)element.Value;
            //        //creature.makeMove(_map, element.Key);
            //    }
            //}*/
            rendering.ShowMap(map);
        }
        public void AddChosenEntity()
        {
            var assembly = Assembly.GetExecutingAssembly();
            var types = assembly.GetTypes().Where(t => t.IsSubclassOf(typeof(Entity)) && !t.IsAbstract).ToList();
            Console.WriteLine("Choose and write added entity:");
            foreach (var type in types)
            {
                Console.WriteLine(type.Name);
            }
            string writtenType = Console.ReadLine();
            Type? chosenType = types.Where(t => t.Name == writtenType)?.First();
            if(chosenType==null)
            {
                Console.WriteLine("Incorrect input value!");
            }
            else
            {
                Entity addedEntity = (Entity)Activator.CreateInstance(chosenType);
                AddEntity(addedEntity);
            }
            //AddEntity(new Entity());
        }
        //private Stack<(Point, Creature)> MapToStack(Dictionary<Point,Entity> map)
        //{
        //    Stack<(Point, Creature)> moveEntities = new();
        //    foreach (var element in map)
        //    {
        //        if(element.Value is Creature)
        //        {
        //            moveEntities.Push((element.Key, (Creature)element.Value));
        //        }
        //    }
        //    return moveEntities;
        //}
        private void AddEntity(Entity entity)
        {
            Point point = map.AddEntity(entity);
            if(entity is Creature && moveEntities.Count!=0)
            {
                var creature = (point, (Creature)entity);
                moveEntities.Push(creature);
                //animalCount++;
            }
        }
        
    }
}
