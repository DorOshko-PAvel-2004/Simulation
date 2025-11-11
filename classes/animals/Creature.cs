using Project2.Interfaces;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project2.classes.animals
{
    internal abstract class Creature:Entity
    {
        //добавить поле-цели для атаки/поедания
        protected int speed;
        protected Type target;
        public int Speed { get { return speed; }  }
        //public virtual void makeMove(Map map,Point point)
        //{//пересмотреть
        //var pointEntities = map.GetMap();
        //(int height, int width) = map.GetSize();
        //var right = new Point(point.X, point.Y + 1);
        //var down = new Point(point.X + 1, point.Y);
        //var left = new Point(point.X, point.Y - 1);
        //var up = new Point(point.X - 1, point.Y);
        //Point newPoint = new();
        //if (!pointEntities.ContainsKey(right) && point.Y + 1 < width)
        //{
        //    newPoint = right;
        //}
        //else if (!pointEntities.ContainsKey(down) && point.X + 1 < height)
        //{
        //    newPoint = down;
        //}
        //else if (!pointEntities.ContainsKey(left) && point.Y - 1 >= 0)
        //{
        //    newPoint = left;
        //}
        //else if (!pointEntities.ContainsKey(up) && point.X - 1 >= 0)
        //{
        //    newPoint = up;
        //}
        //map.MoveEntity(point, newPoint, this);
        // }
        public virtual void makeMove(Map map, Point point)
        {
            for (int step = 0; step < speed; step++)
            {
                Point? optionalTarget = map.GetHitPoint(point, target);
                if (optionalTarget != null)
                {
                    var aim = (Point)optionalTarget;
                    var hitedEntity = map.GetEntity(aim) as IHarmful;
                    if (target.Equals(hitedEntity.GetType()))
                    {
                        hitedEntity.GetHarm(map, aim, this);
                    }
                }
                else
                {
                    var movePoint = map.GetPointForMove(point);
                    if (!map.ContainsEntity(movePoint))
                    {
                        map.MoveEntity(point, movePoint, this);
                        point = movePoint;
                    }
                }
            }
        }

    }
}
