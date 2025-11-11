using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project2.classes.Actions.Abstracts
{
    internal abstract class IInitAction:IAction
    {
        protected int id;
        public string ActionMessage { get; }
        public IInitAction(int id) { }
        public void GetMessage()
        {
            Console.WriteLine(ActionMessage);
        }
        public abstract void Invoke(Simulation simulation);

        //Паттерн СТРАТЕГИЯ
        public bool isAppliable(int id)
        {
            return this.id == id;
        }
        public bool isAppliable(string id)
        {
            return this.id.ToString() == id;
        }
    }
}
