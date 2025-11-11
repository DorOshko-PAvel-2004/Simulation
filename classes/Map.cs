using Project2.classes.animals;
using Project2.Interfaces;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace Project2.classes
{
    internal class Map
    {
        public int width;
        public int height;
        Random random = new Random();
        public Dictionary<Point, Entity> map = new Dictionary<Point, Entity>();////поменять местами! /done
        public Map(int width, int height)
        {
            this.width = width;
            this.height = height;
        }

        public Point AddEntity(Entity entity)
        {
            Point point;
            do
            {
                point = new Point(random.Next(height), random.Next(width));
                if (!map.ContainsKey(point))
                {
                    break;
                }
            } while (true);
            map.Add(point, entity);
            return point;
        } 
        public Dictionary<Point,Entity> GetMap()
        {
            return map;
        }

        public (int,int) GetSize()
        {
            return (height,width);
        }
        //public PointStatus CheckPointStatus(Point point)
        //{
        //    return map.ContainsKey(point) ? map[point] is IHarmful ? PointStatus.Hit 
        //        : PointStatus.Occupied : PointStatus.Empty;

        //}
        public Point GetPointForMove(Point point) 
        {
            var right = new Point(point.X, point.Y + 1);
            var down = new Point(point.X + 1, point.Y);
            var left = new Point(point.X, point.Y - 1);
            var up = new Point(point.X - 1, point.Y);
            Point newPoint = new();
            if (!map.ContainsKey(right) && point.Y + 1 < width)
            {
                newPoint = right;
            }
            else if (!map.ContainsKey(down) && point.X + 1 < height)
            {
                newPoint = down;
            }
            else if (!map.ContainsKey(left) && point.Y - 1 >= 0)
            {
                newPoint = left;
            }
            else if (!map.ContainsKey(up) && point.X - 1 >= 0)
            {
                newPoint = up;
            }
            return newPoint;
        }
        ////////а если IHarmful, но не может нанести урона? искать дальше или двигаться?

        public Point? GetHitPoint(Point point, Type target)
        {
            var right = new Point(point.X, point.Y + 1);
            var down = new Point(point.X + 1, point.Y);
            var left = new Point(point.X, point.Y - 1);
            var up = new Point(point.X - 1, point.Y);
            //Point hitPoint = new(-1,-1);
            //вроде решил проблему с несколькими ненужными уязвимыми 

            if (map.ContainsKey(right) && map[right].GetType().Equals(target))
            {
                return right;
            }
            else if (map.ContainsKey(down) && map[down].GetType().Equals(target))
            {
                return down;
            }
            else if (map.ContainsKey(left) && map[left].GetType().Equals(target))
            {
                return left;
            }
            else if (map.ContainsKey(up) && map[up].GetType().Equals(target))
            {
                return up;
            }
            return null;
        }

        public void MoveEntity(Point oldPoint, Point newPoint, Creature creature)
        {
            map.Remove(oldPoint);
            map[newPoint] = creature; 
            Console.WriteLine($"\n Creature {creature.GetType().Name} make move from {oldPoint.X}:{oldPoint.Y}\n");
        }
        public void KillEntity(Point point)
        {
            map.Remove(point);
        }
        public Entity GetEntity(Point point)
        {
            return map[point];
        }
        public bool ContainsEntity(Point point)
        {
            return map.ContainsKey(point);
        }
        public Stack<(Point, Creature)> MapToCreatureStack()
        {
            Stack<(Point, Creature)> moveEntities = new();
            foreach (var element in map)
            {
                if (element.Value is Creature)
                {
                    moveEntities.Push((element.Key, (Creature)element.Value));
                }
            }
            return moveEntities;
        }
    }
}
