using Project2.classes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project2.Interfaces
{
    public interface ITurn
    {
        void NextTurn();
        void NextStep();
        void AddChosenEntity();
    }
}
