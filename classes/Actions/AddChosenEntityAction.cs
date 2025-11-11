using Project2.classes.Actions.Abstracts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project2.classes.Actions
{
    internal class AddChosenEntityAction:ITurnAction
    {
        public AddChosenEntityAction(int id) : base(id)
        {
            base.id = id;
        }
        public override void Invoke(Simulation simulation)
        {
            simulation.AddChosenEntity();
        }
    }
}
