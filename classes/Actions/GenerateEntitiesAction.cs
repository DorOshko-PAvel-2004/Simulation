using Project2.classes.Actions.Abstracts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace Project2.classes.Actions
{
    internal class GenerateEntitiesAction : IInitAction
    {
        public GenerateEntitiesAction(int id) : base(id)
        {
            base.id = id;
        }

        public override void Invoke(Simulation simulation)
        {
            simulation.GenerateEntities();
        }
    }
}
